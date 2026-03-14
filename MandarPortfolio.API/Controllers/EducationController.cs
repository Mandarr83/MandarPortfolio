using Microsoft.AspNetCore.Mvc;
using MandarPortfolio.API.Models;
using MandarPortfolio.API.Services;

namespace MandarPortfolio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EducationController : ControllerBase
{
    private readonly EducationService _educationService;

    public EducationController(EducationService educationService)
    {
        _educationService = educationService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Education>>> GetAll()
    {
        var educations = await _educationService.GetAllAsync();
        return Ok(educations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Education>> GetById(string id)
    {
        var education = await _educationService.GetByIdAsync(id);
        if (education is null) return NotFound();
        return Ok(education);
    }

    [HttpPost]
    public async Task<ActionResult> Create(Education education)
    {
        await _educationService.CreateAsync(education);
        return CreatedAtAction(nameof(GetById), new { id = education.Id }, education);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, Education education)
    {
        var existing = await _educationService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        education.Id = id;
        await _educationService.UpdateAsync(id, education);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var existing = await _educationService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _educationService.DeleteAsync(id);
        return NoContent();
    }
}
