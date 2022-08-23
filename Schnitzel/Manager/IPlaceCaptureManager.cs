using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IPlaceCaptureManager
{
    /// <summary>
    /// Creates a new PlaceCapture object if no other object with <param name="place"></param> and
    /// <param name="team"></param> exists, which states that a team has captured the <param name="place"></param>
    /// If the UniquePoints of <param name="place"></param> is 0 the Points will be determined from the configuration
    /// and the PlacePoint of the place which is stored in the database.
    /// If the UniquePoints of <param name="place"></param> is greater than 0 the Points will be used from the
    /// UniquePoints attribute.
    /// </summary>
    /// <param name="place">which has been captured</param>
    /// <param name="team">who captured the place</param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Create(Place place, Team team);
    /// <summary>
    /// Determines if a team has captured a place.
    /// </summary>
    /// <param name="place">which to check</param>
    /// <param name="team">to check</param>
    /// <returns>true if a team has captured the <param name="place"></param></returns>
    public Task<bool> Exists(Place place, Team team);

    Task<List<PlaceCapture>> Load(Team team);
}