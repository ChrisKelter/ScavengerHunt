using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using Schnitzel.Manager.Exception;
using Schnitzel.Manager.impl;

namespace Schnitzel.Controllers;

[Authorize]
[Route("api/[controller]")]  
[ApiController]  
public class MilestoneController : ControllerBase
{
    private readonly IMilestoneManager _milestoneManager;
    public MilestoneController(IMilestoneManager milestoneManager)
    {
        _milestoneManager = milestoneManager;
    }
    
    [HttpGet]
    public Task<Milestone?> GetById(string id)
    {
        return _milestoneManager.LoadById(id);
    }

    [HttpGet]
    public Task<bool> ExistsMilestone(string milestone)
    {
        return _milestoneManager.Exists(milestone);
    }

    [HttpPost]
    public async Task<ActionResult> CreateMilestone(Milestone milestone)
    {
        Milestone newMilestone = new()
        {
            Title = milestone.Title,
            Description = milestone.Description,
            Points = milestone.Points

        };

        var res = await _milestoneManager.Create(newMilestone);
        if (res.Succeeded) return Ok(newMilestone);
        return BadRequest();
    }

    [HttpPost]
    public async Task<ActionResult> Update(Milestone milestone)
    {
        var oldMilesone = await _milestoneManager.LoadById(milestone.Id);
        if (oldMilesone is null) return new NotFoundResult();
        
        oldMilesone.Title = milestone.Title;
        oldMilesone.Description = milestone.Description;
        oldMilesone.MilestoneStart = milestone.MilestoneStart;
        oldMilesone.MilestoneEnd = milestone.MilestoneEnd; 

        var res = await _milestoneManager.Update(oldMilesone);
        if (res.Succeeded) return Ok(oldMilesone);
        return BadRequest();
    }

    [HttpDelete]
    public async Task<ActionResult> Remove(String id)
    {
        var milestone = await _milestoneManager.LoadById(id);

        if (milestone is null) return new NotFoundResult();
        var res = await _milestoneManager.Remove(milestone);
        if (res.Succeeded) return Ok();
        return BadRequest();
    }
    
    [HttpGet]
    public async Task<ActionResult> LoadAll()
    {
        return Ok(await _milestoneManager.All());
    }
}