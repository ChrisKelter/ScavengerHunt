using Schnitzel.Data;

namespace Schnitzel.Manager.impl;

/// <summary>
/// DbContextManager is responsible querying the underlying database
/// the provided methods for creating, updating and deleting entity should be used.
/// For selecting the appropriate data the field DbContext should be used.
/// </summary>
public class DbContextManager : IContextManager
{
    private readonly SchnitzelDbContext _dbContext;
    private readonly ILogger<DbContextManager> _logger;


    /// <summary>
    /// Database context for querying the database
    /// </summary>
    public SchnitzelDbContext DbContext => _dbContext;

    public DbContextManager(SchnitzelDbContext dbContext, ILogger<DbContextManager> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Creates the new <paramref name="entity"/> in the database
    /// The passed entity <paramref name="entity"/> will be tracked by the database and will so be updated by its reference
    /// If the operation fails the appropriate error and state will be returned.
    /// If the operation succeeds the <see cref="ManagerResult"/> will be set to successful.
    /// </summary>
    /// <param name="entity">to create, after the successful operation it contains all new/updated contend and can be used afterwards</param>
    /// <typeparam name="TEntity">type of the entity</typeparam>
    /// <returns>result succeeded or failed with error information</returns>
    public async Task<ManagerResult> Create<TEntity>(TEntity entity) where TEntity : class
    {
        _dbContext.Set<TEntity>().Add(entity);
        _logger.LogInformation("Creating {EntityType}", typeof(TEntity).Name);
        return await SaveContextChanges();
    }

    /// <summary>
    /// updated the passed <paramref name="entity"/> in the database
    /// The passed entity <paramref name="entity"/> will be tracked by the database and will so be updated by its reference
    /// If the operation fails the appropriate error and state will be returned.
    /// If the operation succeeds the <see cref="ManagerResult"/> will be set to successful.
    /// </summary>
    /// <param name="entity">to update, after the successful operation it contains all new/updated contend and can be used afterwards</param>
    /// <typeparam name="TEntity">type of the entity</typeparam>
    /// <returns>result succeeded or failed with error information</returns>
    public async Task<ManagerResult> Update<TEntity>(TEntity entity) where TEntity : class
    {
        _dbContext.Set<TEntity>().Update(entity);
        _logger.LogInformation("Updating {EntityType}", typeof(TEntity).Name);
        return await SaveContextChanges();
    }

    /// <summary>
    /// Remove the passed <paramref name="entity"/> from the database
    /// If the operation fails the appropriate error and state will be returned.
    /// If the operation succeeds the <see cref="ManagerResult"/> will be set to successful.
    /// </summary>
    /// <param name="entity">to remove</param>
    /// <typeparam name="TEntity">type of the entity</typeparam>
    /// <returns>result succeeded or failed with error information</returns>
    public async Task<ManagerResult> Remove<TEntity>(TEntity entity) where TEntity : class
    {
        _dbContext.Set<TEntity>().Remove(entity);
        _logger.LogInformation("Removing {EntityType}", typeof(TEntity).Name);
        return await SaveContextChanges();
    }

    /// <summary>
    /// Saves the changes of all tracked entries and returns the result as <see cref="ManagerResult"/> 
    /// </summary>
    /// <returns>result succeeded or failed with error information</returns>
    public async Task<ManagerResult> SaveContextChanges()
    {
        try
        {
            await _dbContext.SaveChangesAsync();
            return ManagerResult.Success;
        }

        catch (System.Exception e)
        {
            _logger.LogError("{Message}", e.Message);
            return ManagerResult.Failed(e.Message);
        }
    }
}