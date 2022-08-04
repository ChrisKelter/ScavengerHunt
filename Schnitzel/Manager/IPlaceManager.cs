using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IPlaceManager
{
    public Task<Place?> Load(string id);
    public Task<ManagerResult> Create(Place place);
    public Task<ManagerResult> Update(Place place);
    public Task<ManagerResult> Remove(Place place);
}