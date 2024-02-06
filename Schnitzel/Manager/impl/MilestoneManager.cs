using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model.MilestoneModels;
using System.Xml.Linq;


namespace Schnitzel.Manager.impl;

public class MilestoneManager : IMilestoneManager
{
    private readonly IContextManager _contextManager;

    public MilestoneManager(IContextManager contextManager)
    {
        _contextManager = contextManager;
    }

    public async Task<ICollection<Milestone>> All()
    {
        return await _contextManager.DbContext.Milestone.ToListAsync();
    }

    public async Task<ManagerResult> Create(Milestone milestone)
    {
        if (await Exists(milestone.Title)) return ManagerResult.Failed("Subject with name already exists");
        return await _contextManager.Create(milestone);
    }

    public async Task<bool> Exists(string milestone)
    {
        return await _contextManager.DbContext.Milestone.AnyAsync(e => e.Title == milestone);
    }

    public async Task<Milestone?> LoadById(string id)
    {
        return await _contextManager.DbContext.Milestone.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<ManagerResult> Remove(Milestone milestone)
    {
        return await _contextManager.Remove(milestone);
    }

    public async Task<ManagerResult> Update(Milestone milestone)
    {
        if (await Exists(milestone.Title)) 
            return ManagerResult.Failed("Subject with name already exists");
            return await _contextManager.Update(milestone);
    }
}