using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager;

public interface IGameManager
{
    Task<Result> Start(ApplicationUser user);
    Task<Result> Submit(string code, ApplicationUser user);
    Task<Result<GameStatus>> Load(ApplicationUser user);
}
