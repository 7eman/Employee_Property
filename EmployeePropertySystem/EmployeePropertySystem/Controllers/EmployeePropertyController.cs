using AutoMapper;
using EmployeePropertySystem.Data;
using EmployeePropertySystem.DTOs;
using EmployeePropertySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class EmployeePropertyController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public EmployeePropertyController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var properties = await _context.EmployeeProperties
                .Include(p => p.Options)
                .ToListAsync();

            var result = properties.Select(p => new
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type,
                IsRequired = p.IsRequired,
                Options = p.Options?.Select(o => o.OptionValue).ToList()
            }).ToList();

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePropertyDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            // Validate dropdown options
            if (dto.Type == PropertyType.Dropdown && (dto.Options == null || !dto.Options.Any()))
            {
                return BadRequest("Dropdown properties must have at least one option");
            }

            var property = new EmployeeProperty
            {
                Name = dto.Name,
                Type = dto.Type,
                IsRequired = dto.IsRequired,
                Options = dto.Options?.Select(o => new EmployeePropertyOption
                {
                    OptionValue = o
                }).ToList()
            };

            _context.EmployeeProperties.Add(property);
            await _context.SaveChangesAsync();

            // Return the created property with ID
            var result = new
            {
                Id = property.Id,
                Name = property.Name,
                Type = property.Type,
                IsRequired = property.IsRequired,
                Options = property.Options?.Select(o => o.OptionValue).ToList()
            };

            return CreatedAtAction(nameof(GetAll), result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}