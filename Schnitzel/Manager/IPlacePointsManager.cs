using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IPlacePointsManager
{
    /// <summary>
    /// Updates the passed <param name="placePoints"></param> entity if it exists in the database according to
    /// the global configured min and differencePoints.
    /// If the Points of <typeparam name="PlacePoints"></typeparam> is greater than the min points of the global
    /// configuration the following update of the Points attribute will be performed:
    /// <code>Math.Max(configuration.MinPoints, placePoints.Points - configuration.DifferencePoints)</code>
    /// If the Points of <typeparam name="PlacePoints"></typeparam> is smaller than the min points of the global
    /// configuration no update will be performed.
    /// </summary>
    /// <param name="placePoints">to update</param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Update(PlacePoints placePoints);
    /// <summary>
    /// Creates a new <typeparam name="PlacePoints"></typeparam> entity form the given <param name="place"></param>.
    /// If UniquePoints of <param name="place"></param> is greater than 0 or for the given <param name="place"></param>
    /// already exists an entity no entity will be created.
    /// If an entity will be created the Points will be set according to the max points in the global configuration.
    /// </summary>
    /// <param name="place"></param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Create(Place place);
    /// <summary>
    /// Determines if a PlacePoints entity exists for a <param name="place"></param>
    /// </summary>
    /// <param name="place">to check</param>
    /// <returns>true if a placePoints entity exists for a <param name="place"></param></returns>
    public Task<bool> Exists(Place place);
}