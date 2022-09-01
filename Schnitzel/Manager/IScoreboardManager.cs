using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager;

public interface IScoreboardManager
{
    Task<Result<List<ScoreBoardEntry>>> Load(ApplicationUser user);
    Task<Result<List<DetailedScoreboardEntry>>> LoadWithDetails(string subjectId);
}