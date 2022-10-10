using System.Security.Cryptography;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;
using Schnitzel.Hubs;
using Schnitzel.Manager.Model;
using static Schnitzel.Manager.ResultExtensions;

namespace Schnitzel.Manager.impl;

public class TeamManager : ITeamManager
{
    public record NameEmptyError() : ErrorResult<Team>("Team name must not be empty");

    public record NameTakenError() : ErrorResult<Team>("Team name already taken");

    public record InvalidAccessCodeError() : ErrorResult<Team>("Invalid access code");

    public record InvalidSubjectError() : ErrorResult<Team>("Invalid subject");

    public record NotInTeamError() : ErrorResult<Team>("Your are not in a team");

    public record TeamFullError() : ErrorResult<Team>("Dieses Team ist bereits voll");

    public record TeamNotFoundError() : ErrorResult<Team>("Dieses Team existiert nicht");

    public record DatabaseError() : ErrorResult<Team>("Database error");

    private readonly IContextManager _contextManager;
    private readonly IHubContext<TeamHub, ITeamHub> _hub;
    private readonly ILogger<TeamManager> _logger;
    private readonly IConfigurationManager _configurationManager;
    private readonly IMailManager _mailManager;

    public TeamManager(IContextManager contextManager, ILogger<TeamManager> logger, IHubContext<TeamHub, ITeamHub> hub,
        IConfigurationManager configurationManager, IMailManager mailManager)
    {
        _contextManager = contextManager;
        _logger = logger;
        _hub = hub;
        _configurationManager = configurationManager;
        _mailManager = mailManager;
    }

    public async Task<Result<Team>> Create(string teamName, ApplicationUser creator)
    {
        if (teamName.Length < 1)
        {
            _logger.LogInformation("{} tried to create a team with empty name", creator.UserName);
            return new NameEmptyError();
        }

        if (IsNameTaken(teamName))
        {
            _logger.LogInformation("{} tried to create a team with existing name {}", creator.UserName, teamName);
            return new NameTakenError();
        }

        await _contextManager.DbContext.Entry(creator).Reference(u => u.Subject).LoadAsync();

        if (await Load(creator) != null)
        {
            _logger.LogInformation("User already in team -> leaving");
            await Leave(creator);
        }

        var team = new Team
        {
            Name = teamName,
            AccessCode = GenerateUniqueAccessCode(),
            Subject = creator.Subject
        };
        team.Members.Add(creator);

        var dbResult = await _contextManager.Create(team);
        if (!dbResult.Succeeded)
        {
            _logger.LogError("Could not create team: {}", dbResult);
            return new DatabaseError();
        }

        return Success(team);
    }

    public async Task<Result<Team>> Join(string accessCode, ApplicationUser user)
    {
        var team = await _contextManager.DbContext.Team.FirstOrDefaultAsync(t => t.AccessCode == accessCode);
        if (team is null) return new InvalidAccessCodeError();

        var configuration = (await _configurationManager.Load())!;
        if (team.Members.Count >= configuration.MaxPlayers) return new TeamFullError();

        await LoadSubject(user);

        if (team.Subject != user.Subject)
        {
            _logger.LogInformation("{}({}) tried to join team {} in other subject {}", user.UserName, user.Subject.Name,
                team.Name, team.Subject.Name);
            return new InvalidSubjectError();
        }

        var currentTeam = await Load(user);
        if (team == currentTeam)
        {
            _logger.LogInformation("User tried to join team they are already in");
            return Success(team);
        }

        if (currentTeam != null)
        {
            _logger.LogInformation("User already in team -> leaving");
            await Leave(user);
        }

        team.Members.Add(user);
        var dbResult = await _contextManager.Update(team);
        if (!dbResult.Succeeded)
        {
            _logger.LogError("could not join team: {}", dbResult);
            return new DatabaseError();
        }

        await _hub.Clients.Group(team.Id).MembershipChanged();
        return Success(team);
    }

    public async Task<Result> Leave(ApplicationUser user)
    {
        var team = await Load(user);
        if (team is null) return new NotInTeamError();

        team.Members.Remove(user);
        var dbResult = await _contextManager.Update(team);
        if (!dbResult.Succeeded)
        {
            _logger.LogError("could not leave team: {}", dbResult);
            return new DatabaseError();
        }

        if (team.Status == TeamStatus.Lobby && team.Members.Count == 0)
        {
            _logger.LogInformation("Team {} is empty and only ever came to lobby -> deleting", team.Name);
            await _contextManager.Remove(team);
        }

        await _hub.Clients.Group(team.Id).MembershipChanged();
        return Success();
    }

    public async Task<Team?> Load(ApplicationUser user)
    {
        await _contextManager.DbContext.Entry(user).Reference(u => u.Team).LoadAsync();
        return user.Team;
    }

    public async Task JoinHub(ApplicationUser user, string connectionId)
    {
        var team = await Load(user);
        if (team is null)
        {
            _logger.LogWarning("{} tried to join team hub without being in a team", user.UserName);
            return;
        }

        await _hub.Groups.AddToGroupAsync(connectionId, team.Id);
        _logger.LogInformation("{} joined team hub for team {} ({})", user.UserName, team.Name, team.Id);
    }

    public async Task<Result> MessageTeam(string teamId, string message, string subject)
    {
        var team = await _contextManager.DbContext.Team.FirstOrDefaultAsync(t => t.Id == teamId);
        if (team is null) return new TeamNotFoundError();

        var recipients = team.Members.Select(u =>
            new MailAddress(u.Email, $"{u.FirstName} {u.LastName}")
        );
        
        var email = new EmailModel(recipients, subject, message);
        await _mailManager.SendMail(email);
        return Success();
    }

    private bool IsNameTaken(string teamName)
    {
        return _contextManager.DbContext.Team
            .Any(t => t.Name == teamName);
    }

    // TODO: Should this be done this way, or with auto-include or by using the subject-manager?
    private async Task LoadSubject(ApplicationUser user)
    {
        await _contextManager.DbContext.Entry(user).Reference(u => u.Subject).LoadAsync();
    }

    private string GenerateUniqueAccessCode()
    {
        while (true)
        {
            var accessCode = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            if (!_contextManager.DbContext.Team.Any(t => t.AccessCode == accessCode)) return accessCode;
        }
    }
}