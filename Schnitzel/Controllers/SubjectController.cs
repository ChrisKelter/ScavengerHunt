using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Manager;

namespace Schnitzel.Controllers;

[Authorize]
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
}