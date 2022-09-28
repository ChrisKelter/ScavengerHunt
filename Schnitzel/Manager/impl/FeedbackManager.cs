using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class FeedbackManager : IFeedbackManager
{
    private readonly IMailManager _mailManager;

    public FeedbackManager(IMailManager mailManager)
    {
        _mailManager = mailManager;
    }

    public async Task Submit(ApplicationUser user, string feedback)
    {
        await _mailManager.SendFeedbackMail(feedback, user);
    }
}