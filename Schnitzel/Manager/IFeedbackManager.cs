using Schnitzel.Data.Model;

namespace Schnitzel.Manager;

public interface IFeedbackManager
{
    Task Submit(ApplicationUser user, string feedback);
}