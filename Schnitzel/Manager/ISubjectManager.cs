using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface ISubjectManager
{
    public Task<Subject?> Load(string id);
    public Task<bool> Exists(string name);
    public Task<ManagerResult> Create(Subject subject);
    public Task<ManagerResult> Update(Subject subject);
    public Task<ManagerResult> Remove(Subject subject);
}