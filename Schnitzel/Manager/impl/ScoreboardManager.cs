using Microsoft.EntityFrameworkCore;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class ScoreboardManager : IScoreboardManager
{
    public record NotInTeamError() : ErrorResult<List<ScoreBoardEntry>>("Your are not in a team");

    public record InvalidStatusError() : ErrorResult<List<ScoreBoardEntry>>("Invalid status for this action");

    public record InvalidSubjectError() : ErrorResult<List<DetailedScoreboardEntry>>("Invalid subject");


    private readonly IContextManager _contextManager;
    private readonly ISubjectManager _subjectManager;

    public ScoreboardManager(IContextManager contextManager, ISubjectManager subjectManager)
    {
        _contextManager = contextManager;
        _subjectManager = subjectManager;
    }

    public async Task<Result<List<ScoreBoardEntry>>> Load(ApplicationUser user)
    {
        await _contextManager.DbContext.Entry(user).Reference(u => u.Team).LoadAsync();
        if (user.Team == null) return new NotInTeamError();
        if (user.Team.Status == TeamStatus.Lobby) return new InvalidStatusError();
        await _contextManager.DbContext.Entry(user.Team).Reference(t => t.Subject).LoadAsync();

        var scoreboard = await ScoreboardQuery(user.Team.Subject)
            .Select(g => new ScoreBoardEntry(
                g.First().Team.Name,
                g.Sum(c => c.Points)
            )).ToListAsync();

        return ResultExtensions.Success(scoreboard);
    }

    public async Task<Result<List<DetailedScoreboardEntry>>> LoadWithDetails(string subjectId)
    {
        var subject = await _subjectManager.Load(subjectId);
        if (subject is null) return new InvalidSubjectError();

        var scoreboard = await ScoreboardQuery(subject)
            .Select(g => new DetailedScoreboardEntry(
                g.First().Team.Name,
                g.Sum(c => c.Points),
                g.First().Team.Members.Select(u => u.UserName)
            )).ToListAsync();

        return ResultExtensions.Success(scoreboard);
    }

    private IQueryable<IGrouping<string, PlaceCapture>> ScoreboardQuery(Subject subject) =>
        _contextManager.DbContext.PlaceCapture
            .Where(capture => capture.Team.Subject == subject && capture.Team.Status != TeamStatus.Lobby)
            .GroupBy(capture => capture.Team.Id)
            .OrderByDescending(g => g.Sum(c => c.Points));
}