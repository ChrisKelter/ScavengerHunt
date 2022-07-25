using Schnitzel.Data.Model;
using Schnitzel.Manager.Model;

namespace Schnitzel.Manager;

public interface IMailManager
{
    public Task SendMail(EmailModel emailModel);
    public Task SendEmailConfirmationMail(ApplicationUser user, string token);
    public Task SendPasswordResetMail(ApplicationUser user, string token);
    public Task SendFeedbackMail(string feedback, ApplicationUser? user);
}