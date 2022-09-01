using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using Schnitzel.Manager.impl;

namespace Schnitzel.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/[controller]")]  
[ApiController]  
public class SubjectController : ControllerBase
{
    private readonly ISubjectManager _subjectManager;
    
    public SubjectController(ISubjectManager subjectManager)
    {
        _subjectManager = subjectManager;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> LoadAll()
    {
        return Ok(await _subjectManager.All());
    }

    [HttpPost]
    public async Task<ActionResult> Create(Subject rawSubject)
    {
        Subject subject = new Subject()
        {
            Name = rawSubject.Name
        };
        var res = await _subjectManager.Create(subject);
        if (res.Succeeded) return Ok(subject);
        return BadRequest();
    }

    [HttpPut]
    public async Task<ActionResult> Update(Subject rawSubject)
    {
        var subject = await _subjectManager.Load(rawSubject.Id);
        if (subject is null) return new NotFoundResult();
        subject.Name = rawSubject.Name;
        var res = await _subjectManager.Update(subject);
        if (res.Succeeded) return Ok(subject);
        return BadRequest();
    }

    [HttpDelete]
    public async Task<ActionResult> Remove(string id)
    {
        var subject = await _subjectManager.Load(id);
        if (subject is null) return new NotFoundResult();
        var res = await _subjectManager.Remove(subject);
        if (res.Succeeded) return Ok();
        return BadRequest();
    }
}