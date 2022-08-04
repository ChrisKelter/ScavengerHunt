using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class PlacePointsManager : IPlacePointsManager
{
    private readonly IContextManager _contextManager;
    private readonly IConfigurationManager _configurationManager;

    public PlacePointsManager(
        IContextManager contextManager,
        IConfigurationManager configurationManager)
    {
        _configurationManager = configurationManager;
        _contextManager = contextManager;
    }

    public async Task<ManagerResult> Update(PlacePoints placePoints)
    {
        if (! await Exists(placePoints.Place)) return ManagerResult.Failed("There exists no entry for this place");
        
        var configuration = await _configurationManager.Load();
        if (configuration is null) return ManagerResult.Failed("Failed to load configuration to create place point entry");

        if (placePoints.Points > configuration.MinPoints)
        {
            placePoints.Points = Math.Max(configuration.MinPoints, placePoints.Points - configuration.DifferencePoints);
            return await _contextManager.Update(placePoints);
        }
        
        return ManagerResult.Success;
    }

    public async Task<ManagerResult> Create(Place place)
    {
        if (place.UniquePoints > 0) return ManagerResult.Failed("Place with unique points is not allowed to have place points");
        
        if (await Exists(place)) return ManagerResult.Failed("Entry does already exist for this place");
        var points = place.UniquePoints;

        var configuration = await _configurationManager.Load();
        if (configuration is null)
            return ManagerResult.Failed("Failed to load configuration to create place point entry");

        var placePoints = new PlacePoints()
        {
            Place = place,
            Points = configuration.MaxPoints
        };
        return await _contextManager.Create(placePoints);
    }

    public Task<bool> Exists(Place place)
    {
        return _contextManager.DbContext.PlacePoints.AnyAsync(e => e.Place.Id == place.Id);
    }
}