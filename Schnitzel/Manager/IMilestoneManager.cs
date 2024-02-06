using System.Security.Claims;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model.MilestoneModels;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IMilestoneManager
{
    public Task<Milestone?> LoadById(string id);
    public Task<bool> Exists(string milestone);
    public Task<ManagerResult> Create(Milestone milestone);
    public Task<ManagerResult> Update(Milestone milestone);
    public Task<ManagerResult> Remove(Milestone milestone);
    public Task<ICollection<Milestone>> All();
}