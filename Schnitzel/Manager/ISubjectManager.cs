using Schnitzel.Controllers;
using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface ISubjectManager
{
    /// <summary>
    /// Load an subject entity according to the passed <param name="id"></param>.
    /// If no subject with the given <param name="id"></param> exists null will be returned.
    /// </summary>
    /// <param name="id">of the subject to load</param>
    /// <returns>Subject</returns>
    public Task<Subject?> Load(string id);
    /// <summary>
    /// Determines if a subject with the given <param name="name"></param> exists.
    /// </summary>
    /// <param name="name">to check</param>
    /// <returns>true if a subject with the given <param name="name"></param> exists.</returns>
    public Task<bool> Exists(string name);
    /// <summary>
    /// Stores the <paramref name="subject"/> if no subject with the same name exists in the database.
    /// </summary>
    /// <param name="subject"></param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Create(Subject subject);
    /// <summary>
    /// Updates the <param name="subject"></param> in the database.
    /// </summary>
    /// <param name="subject"></param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Update(Subject subject);
    /// <summary>
    /// Removes the <param name="subject"></param> from the database.
    /// TODO: check cascade delete!!!
    /// </summary>
    /// <param name="subject"></param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Remove(Subject subject);

    /// <summary>
    /// Loads all subjects from the database
    /// </summary>
    /// <returns>list of all subjects</returns>
    public Task<List<Subject>> All();
}