using Microsoft.EntityFrameworkCore;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using static Schnitzel.Manager.ResultExtensions;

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

        var scores = await ScoreboardQuery(user.Team.Subject)
            .Select(g => new
            {
                g.First().Team.Name,
                Score = g.Sum(c => c.Points)
            }).ToListAsync();

        var ranks = CalculateRanks(scores.Select(s => s.Score));
        var scoreboard = scores
            .Zip(ranks, (s, r) => new ScoreBoardEntry(s.Name, s.Score, r))
            .ToList();

        return Success(scoreboard);
    }

    public async Task<Result<List<DetailedScoreboardEntry>>> LoadWithDetails(string subjectId)
    {
        var subject = await _subjectManager.Load(subjectId);
        if (subject is null) return new InvalidSubjectError();

        var scores = await ScoreboardQuery(subject)
            .Select(g => new
            {
                g.First().Team.Name,
                Score = g.Sum(c => c.Points),
                Team = g.First().Team
            }).ToListAsync();

        var ranks = CalculateRanks(scores.Select(s => s.Score));
        var scoreboard = scores
            .Zip(ranks, (s, r) => new DetailedScoreboardEntry(s.Name, s.Score, r,
                s.Team.Members.Select(m => $"{m.UserName} - {m.FirstName} {m.LastName} - {m.Email}"), s.Team.Id))
            .ToList();


        return Success(scoreboard);
    }

    private static IEnumerable<int> CalculateRanks(IEnumerable<int> scores)
    {
        var rank = 0;
        int? previousPoints = null;

        foreach (var points in scores)
        {
            if (points != previousPoints)
            {
                rank++;
                previousPoints = points;
            }

            yield return rank;
        }
    }

    private IQueryable<IGrouping<string, PlaceCapture>> ScoreboardQuery(Subject subject) =>
        _contextManager.DbContext.PlaceCapture
            .Where(capture => capture.Team.Subject == subject && capture.Team.Status != TeamStatus.Lobby)
            .Include(capture => capture.Team.Members)
            .GroupBy(capture => capture.Team.Id)
            .OrderByDescending(g => g.Sum(c => c.Points));
}