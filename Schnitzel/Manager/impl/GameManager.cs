using Microsoft.AspNetCore.SignalR;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Hubs;
using static Schnitzel.Manager.ResultExtensions;

namespace Schnitzel.Manager.impl;

public class GameManager : IGameManager
{
    public record InvalidCodeError() : ErrorResult("Invalid place code");

    public record NotInTeamError() : ErrorResult<GameStatus>("Your are not in a team");

    public record InvalidStatusError() : ErrorResult<GameStatus>("Invalid status for this action");

    public record DatabaseError() : ErrorResult("Database error");

    public record InvalidSubjectError() : ErrorResult("Invalid subject");

    public record ResubmitError() : ErrorResult("Already submitted this place");


    private readonly ITeamManager _teamManager;
    private readonly IContextManager _contextManager;
    private readonly ILogger<GameManager> _logger;
    private readonly IPlaceManager _placeManager;
    private readonly IPlaceCaptureManager _placeCaptureManager;
    private readonly IHubContext<TeamHub, ITeamHub> _teamHub;
    private readonly IHubContext<ScoreboardHub, IScoreboardHub> _scoreboardHub;
    private readonly IConfigurationManager _configurationManager;


    public GameManager(ITeamManager teamManager, IContextManager contextManager, ILogger<GameManager> logger,
        IPlaceManager placeManager, IPlaceCaptureManager placeCaptureManager, IHubContext<TeamHub, ITeamHub> teamHub,
        IHubContext<ScoreboardHub, IScoreboardHub> scoreboardHub, IConfigurationManager configurationManager)
    {
        _teamManager = teamManager;
        _contextManager = contextManager;
        _logger = logger;
        _placeManager = placeManager;
        _placeCaptureManager = placeCaptureManager;
        _teamHub = teamHub;
        _scoreboardHub = scoreboardHub;
        _configurationManager = configurationManager;
    }


    public async Task<Result> Start(ApplicationUser user)
    {
        var team = await _teamManager.Load(user);
        if (team == null) return new NotInTeamError();
        if (team.Status != TeamStatus.Lobby) return new InvalidStatusError();
        if (await IsInactive()) return new InvalidStatusError();
        team.Status = TeamStatus.Searching;
        var dbResult = await _contextManager.Update(team);
        if (!dbResult.Succeeded)
        {
            _logger.LogError("{} ({}) could not start game: {}", user.UserName, team.Name, dbResult);
        }

        await _teamHub.Clients.Group(team.Id).StatusChanged();
        return Success();
    }

    public async Task<Result> Submit(string code, ApplicationUser user)
    {
        var team = await _teamManager.Load(user);
        if (team == null) return new NotInTeamError();
        if (team.Status != TeamStatus.Searching) return new InvalidStatusError();
        if (await IsInactive()) return new InvalidStatusError();

        var place = await _placeManager.Load(code);
        if (place == null) return new InvalidCodeError();

        await _contextManager.DbContext.Entry(place).Reference(p => p.Subject).LoadAsync();

        if (place.Subject != null && place.Subject != team.Subject) return new InvalidSubjectError();

        var captureResult = await _placeCaptureManager.Create(place, team);
        if (!captureResult.Succeeded)
        {
            _logger.LogError("{} ({}) could not capture place {}: {}", user.UserName, team.Name, place.Name,
                captureResult);
            
            // TODO: change result type of PlaceCaptureManager to typed Result so this can be checked without string comparison
            return captureResult.Errors.Any(e => e.Contains("exists already"))
                ? new ResubmitError()
                : new DatabaseError();
        }

        await _teamHub.Clients.Group(team.Id).LocationFound();
        await _scoreboardHub.Clients.All.Updated(team.Subject.Id);

        var (_, notFound) = await TeamPlaces(team);
        if (notFound.Count == 0)
        {
            team.Status = TeamStatus.Finished;
            await _contextManager.Update(team);
            await _teamHub.Clients.Group(team.Id).StatusChanged();
        }

        return Success();
    }

    public async Task<Result<GameStatus>> Load(ApplicationUser user)
    {
        var team = await _teamManager.Load(user);
        if (team == null) return new NotInTeamError();
        if (team.Status == TeamStatus.Lobby) return new InvalidStatusError();
        var (found, notFound) = await TeamPlaces(team);

        return Success(new GameStatus(found, notFound));
    }

    private async Task<(List<PlaceCapture> found, List<Place> notFound)> TeamPlaces(Team team)
    {
        await _contextManager.DbContext.Entry(team).Reference(t => t.Subject).LoadAsync();
        var places = await _placeManager.Load(team.Subject);
        var found = await _placeCaptureManager.Load(team);
        var notFound = places.Where(p => found.All(pc => pc.Place != p)).ToList();
        return (found, notFound);
    }

    private async Task<bool> IsInactive() => await _configurationManager.Load() is not { Active: true };
}