using System.Diagnostics.Contracts;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class PlaceCaptureManager : IPlaceCaptureManager
{
    private readonly IPlacePointsManager _placePointsManager;
    private readonly IContextManager _contextManager;

    public PlaceCaptureManager(
        IPlacePointsManager placePointsManager,
        IContextManager contextManager)
    {
        _contextManager = contextManager;
        _placePointsManager = placePointsManager;
    }
    
    public async Task<ManagerResult> Create(Place place, Team team)
    {
        if (await Exists(place, team)) return ManagerResult.Failed("result exists already for this team");

        if (place.UniquePoints != null)
        {
            return await CreateWithUniquePoints(place, team);
        }

        return await CreateByPlacePointsAndUpdatePlacePoints(place, team);
    }

    private async Task<ManagerResult> CreateWithUniquePoints(Place place, Team team)
    {
        var placeCaptureUniquePoints = new PlaceCapture
        {
            Place = place,
            Team = team,
            Points = place.UniquePoints.GetValueOrDefault()
        };
        return await _contextManager.Create(placeCaptureUniquePoints);
    }

    private async Task<ManagerResult> CreateByPlacePointsAndUpdatePlacePoints(Place place, Team team)
    {
        if (!await _placePointsManager.Exists(place))
        {
            var res = await _placePointsManager.Create(place);
            if (!res.Succeeded) return res;
        }
        
        await _contextManager.DbContext.Entry(place).Reference(p=>p.PlacePoints).LoadAsync();
        if (place.PlacePoints is null) return ManagerResult.Failed("PlacePoints does not exist for this place!");

        var placeCapture = new PlaceCapture
        {
            Place = place,
            Team = team,
            Points = place.PlacePoints.Points
        };
        var placeCaptureResult = await _contextManager.Create(placeCapture);
        if (!placeCaptureResult.Succeeded) return placeCaptureResult;

        var updatePlacePointsResult = await _placePointsManager.Update(place.PlacePoints);
        if (!updatePlacePointsResult.Succeeded) return ManagerResult.Failed("Update of place points failed");
        
        return ManagerResult.Success;
    }

    public async Task<bool> Exists(Place place, Team team)
    {
        return await _contextManager.DbContext.PlaceCapture.
            AnyAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
    }

    public async Task<List<PlaceCapture>> Load(Team team)
    {
        return await _contextManager.DbContext.PlaceCapture.
            Where(p => p.Team == team).ToListAsync();
    }
}