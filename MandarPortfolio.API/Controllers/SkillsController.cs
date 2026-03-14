using Microsoft.AspNetCore.Mvc;
using MandarPortfolio.API.Models;
using MandarPortfolio.API.Services;

namespace MandarPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly SkillsService _skillsService;

    public SkillsController(SkillsService skillsService)
    {
        _skillsService = skillsService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Skill>>> GetAll()
    {
        var skills = await _skillsService.GetAllAsync();
        return Ok(skills);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Skill>> GetById(string id)
    {
        var skill = await _skillsService.GetByIdAsync(id);
        if (skill is null) return NotFound();
        return Ok(skill);
    }

    [HttpPost]
    public async Task<ActionResult> Create(Skill skill)
    {
        await _skillsService.CreateAsync(skill);
        return CreatedAtAction(nameof(GetById), new { id = skill.Id }, skill);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, Skill skill)
    {
        var existing = await _skillsService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        skill.Id = id;
        await _skillsService.UpdateAsync(id, skill);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var existing = await _skillsService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _skillsService.DeleteAsync(id);
        return NoContent();
    }
}
