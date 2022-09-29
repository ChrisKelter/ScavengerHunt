using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Manager;
using static Schnitzel.Data.Model.UserRoles;

namespace Schnitzel.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FeedbackController : ControllerBase
{
    private readonly IApplicationUserManager _userManager;
    private readonly IFeedbackManager _feedbackManager;

    public FeedbackController(IApplicationUserManager userManager, IFeedbackManager feedbackManager)
    {
        _userManager = userManager;
        _feedbackManager = feedbackManager;
    }


    [Authorize(Roles = Admin)]
    [HttpPost]
    public async Task Submit(FeedbackRequest request)
    {
        var user = await _userManager.RequireCurrentUser(User);
        await _feedbackManager.Submit(user, request.Feedback);
    }
}

public record FeedbackRequest(string Feedback);