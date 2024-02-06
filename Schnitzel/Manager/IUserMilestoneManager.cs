using System.Security.Claims;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IUserMilestoneManager
{
    public Task<UserMilestone?> LoadById(string id);
    public Task<bool> Exists(string title);
    public Task<ManagerResult> Create(UserMilestone userMilestone);
    public Task<ManagerResult> Update(UserMilestone userMilestone);
    public Task<ManagerResult> Remove(UserMilestone userMilestone);
    public Task<ICollection<UserMilestone>> All();
}