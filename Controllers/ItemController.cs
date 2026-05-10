using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemController : ControllerBase
{
    private readonly IItemService _service;

    public ItemController(IItemService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("Id must be a positive integer.");

        var item = await _service.GetByIdAsync(id);
        if (item == null)
            return NotFound($"Item with Id {id} was not found.");

        return Ok(item);
    }

    // Returns the first N items that are active and have a passing value (>= 5)
    [HttpGet("passing/top/{n:int}")]
    public async Task<IActionResult> GetTopPassingActive(int n)
    {
        if (n <= 0)
            return BadRequest("N must be a positive integer.");

        var items = await _service.GetTopPassingActiveAsync(n);
        return Ok(items);
    }
}
