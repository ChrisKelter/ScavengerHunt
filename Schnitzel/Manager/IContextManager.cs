using Schnitzel.Data;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IContextManager
{
    public SchnitzelDbContext DbContext { get; }
    public Task<ManagerResult> Create<TEntity>(TEntity entity) where TEntity : class;

    public Task<ManagerResult> Update<TEntity>(TEntity entity) where TEntity : class;

    public Task<ManagerResult> Remove<TEntity>(TEntity entity) where TEntity : class;

    public Task<ManagerResult> SaveContextChanges();
}