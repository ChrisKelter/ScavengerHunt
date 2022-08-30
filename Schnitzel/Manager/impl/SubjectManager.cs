using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class SubjectManager : ISubjectManager
{
    private readonly IContextManager _contextManager;

    public SubjectManager(IContextManager contextManager)
    {
        _contextManager = contextManager;
    }
    
    public async Task<Subject?> Load(string id)
    {
        return await _contextManager.DbContext.Subject.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Subject>> All()
    {
        return await _contextManager.DbContext.Subject.ToListAsync();
    }

    public async Task<bool> Exists(string name)
    {
        return await _contextManager.DbContext.Subject.AnyAsync(e => e.Name == name);
    }

    public async Task<ManagerResult> Create(Subject subject)
    {
        if (await Exists(subject.Name)) return ManagerResult.Failed("Subject with name already exists");
        return await _contextManager.Create(subject);
    }

    public async Task<ManagerResult> Update(Subject subject)
    {
        if (await Exists(subject.Name)) return ManagerResult.Failed("Subject with name already exists");
        return await _contextManager.Update(subject);
    }

    public async Task<ManagerResult> Remove(Subject subject)
    {
        return await _contextManager.Remove(subject);
    }
}