using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using Schnitzel.Manager.impl;
using SQLitePCL;

namespace Schnitzel.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/[controller]")]  
[ApiController]  
public class PlaceController : ControllerBase
{
    private readonly IPlaceManager _placeManager;
    private readonly ISubjectManager _subjectManager;

    public PlaceController(IPlaceManager placeManager, ISubjectManager subjectManager)
    {
        _placeManager = placeManager;
        _subjectManager = subjectManager;
    }
    
    [HttpGet]
    public async Task<ActionResult> LoadAll()
    {
        return Ok(await _placeManager.All());
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Place rawPlace)
    {
        var subject = rawPlace.Subject is null ? null : await _subjectManager.Load(rawPlace.Subject.Id);

        
        Place newPlace = new Place()
        {
            Name = rawPlace.Name,
            Description = rawPlace.Description,
            UniquePoints = rawPlace.UniquePoints,
            Coordinates = rawPlace.Coordinates,
            Subject = subject
        };
        var res = await _placeManager.Create(newPlace);
        if (res.Succeeded) return Ok(newPlace);
        return new BadRequestResult();
    }
    
    [HttpPut]
    public async Task<ActionResult> Update([FromBody] Place rawPlace)
    {
        var place = await _placeManager.Load(rawPlace.Id);
        if (place is null) return NotFound();
        await _placeManager.LoadSubject(place); // load subject for place
        
        var subject = rawPlace.Subject is null ? null : await _subjectManager.Load(rawPlace.Subject.Id);
        place.Name = rawPlace.Name;
        place.Description = rawPlace.Description;
        place.UniquePoints = rawPlace.UniquePoints;
        place.Coordinates = rawPlace.Coordinates;
        place.Subject = subject;
        
        var res = await _placeManager.Update(place);
        if (res.Succeeded) return Ok(place);
        return new BadRequestResult();
    }

    [HttpDelete]
    public async Task<ActionResult> Remove(string id)
    {
        var place = await _placeManager.Load(id);
        if (place is null) return new NotFoundResult();
        var res = await _placeManager.Remove(place);
        if (res.Succeeded) return Ok();
        return new BadRequestResult();
    }
}