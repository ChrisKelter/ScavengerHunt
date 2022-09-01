using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class PlaceManager : IPlaceManager
{
    private readonly IContextManager _contextManager;

    public PlaceManager(IContextManager contextManager)
    {
        _contextManager = contextManager;
    }
    
    public async Task<Place?> Load(string id)
    {
        return  await _contextManager.DbContext.Place.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task LoadSubject(Place place)
    {
        await _contextManager.DbContext.Entry(place).Reference(p => p.Subject).LoadAsync();
    }
    public async Task<List<Place>> Load(Subject subject)
    {
        return await _contextManager.DbContext.Place.Where(p => p.Subject == subject || p.Subject == null).ToListAsync();
    }

    public async Task<List<Place>> All()
    {
        return await _contextManager.DbContext.Place.Include(p => p.Subject).ToListAsync();
    }

    public async Task<ManagerResult> Create(Place place)
    {
        return await _contextManager.Create(place);
    }

    public async Task<ManagerResult> Update(Place place)
    {
        return await _contextManager.Update(place);
    }

    public async Task<ManagerResult> Remove(Place place)
    {
        return await _contextManager.Remove(place);
    }
}