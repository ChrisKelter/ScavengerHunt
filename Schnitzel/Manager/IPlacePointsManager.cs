using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IPlacePointsManager
{
    public Task<ManagerResult> Update(PlacePoints placePoints);
    public Task<ManagerResult> Create(Place place);
    public Task<bool> Exists(Place place);
}