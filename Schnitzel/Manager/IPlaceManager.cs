using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IPlaceManager
{
    /// <summary>
    /// Loads a place from with the given <param name="id"></param> form the database.
    /// If the place does not exit <value>null</value> will be returned.
    /// </summary>
    /// <param name="id">of the place</param>
    /// <returns>the place with the given <param name="id"></param></returns>
    public Task<Place?> Load(string id);
    
    public Task<List<Place>> Load(Subject subject);
    /// <summary>
    /// Creates a new place object if no other place with the same Id exists.
    /// </summary>
    /// <param name="place">to create</param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Create(Place place);
    /// <summary>
    /// Updates the values of the entity <param name="place"></param> if it already exists in the database.
    /// </summary>
    /// <param name="place">to update</param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Update(Place place);
    /// <summary>
    /// Removes the given <param name="place"></param> from the database.
    /// TODO: check cascade delete!!!
    /// </summary>
    /// <param name="place">to remove</param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Remove(Place place);
    /// <summary>
    /// Loads all stored places
    /// </summary>
    /// <returns>a list of all stored places</returns>
    public Task<List<Place>> All();

    public Task LoadSubject(Place place);
}