using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IConfigurationManager
{
    /// <summary>
    /// Loaded the configuration form the database.
    /// If no configuration is stored in the database it creates  the default configuration, stores it
    /// in the database and returns it.
    /// </summary>
    /// <returns>Configuration</returns>
    public Task<Configuration?> Load();
    /// <summary>
    /// Saved the changes in <param name="configuration"></param> in the database.
    /// </summary>
    /// <param name="configuration">to update</param>
    /// <returns>ManagerResult which gives information if the operation was successful or not</returns>
    public Task<ManagerResult> Update(Configuration configuration);

    /// <summary>
    /// Resets the entire game
    /// 1. Removes all place Points entries (count begins with max. value of config)
    /// 2. Removes all scanned places
    /// 3. Removes all teams
    /// 4. Removes all users that do not have the admin role
    /// </summary>
    /// <returns></returns>
    public Task ResetGame();
}