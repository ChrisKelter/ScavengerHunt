using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;
using System.Xml.Linq;


namespace Schnitzel.Manager.impl;

public class UserMilestoneManager : IUserMilestoneManager
{
    private readonly IContextManager _contextManager;

    public UserMilestoneManager(IContextManager contextManager)
    {
        _contextManager = contextManager;
    }

    public async Task<ICollection<UserMilestone>> All()
    {
        return await _contextManager.DbContext.UserMilestone.ToListAsync();
    }

    public async Task<ManagerResult> Create(UserMilestone userMilestone)
    {
        if (await Exists(userMilestone.Id)) return ManagerResult.Failed("Subject with name already exists");
        return await _contextManager.Create(userMilestone);
    }

    public async Task<bool> Exists(string milestone)
    {
        return await _contextManager.DbContext.Milestone.AnyAsync(e => e.Title == milestone);
    }

    public async Task<UserMilestone?> LoadById(string id)
    {
        return await _contextManager.DbContext.UserMilestone.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<ManagerResult> Remove(UserMilestone userMilestone)
    {
        return await _contextManager.Remove(userMilestone);
    }

    public async Task<ManagerResult> Update(UserMilestone userMilestone)
    {
        if (await Exists(userMilestone.Id)) 
            return ManagerResult.Failed("Subject with name already exists");
            return await _contextManager.Update(userMilestone);
    }
}