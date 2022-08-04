using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IPlaceCaptureManager
{
    public Task<ManagerResult> Create(Place place, Team team);
    public Task<bool> Exists(Place place, Team team);
}