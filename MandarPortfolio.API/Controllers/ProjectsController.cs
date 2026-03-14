using Microsoft.AspNetCore.Mvc;
using MandarPortfolio.API.Models;
using MandarPortfolio.API.Services;

namespace MandarPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ProjectsService _projectsService;

    public ProjectsController(ProjectsService projectsService)
    {
        _projectsService = projectsService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Project>>> GetAll()
    {
        var projects = await _projectsService.GetAllAsync();
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Project>> GetById(string id)
    {
        var project = await _projectsService.GetByIdAsync(id);
        if (project is null) return NotFound();
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult> Create(Project project)
    {
        await _projectsService.CreateAsync(project);
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, Project project)
    {
        var existing = await _projectsService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        project.Id = id;
        await _projectsService.UpdateAsync(id, project);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var existing = await _projectsService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _projectsService.DeleteAsync(id);
        return NoContent();
    }
}
