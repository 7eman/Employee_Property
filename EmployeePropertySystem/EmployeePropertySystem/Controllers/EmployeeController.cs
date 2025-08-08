using AutoMapper;
using EmployeePropertySystem.Data;
using EmployeePropertySystem.DTOs;
using EmployeePropertySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeePropertySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Create Employee
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDTO dto)
        {
            var employee = new Employee
            {
                EmployeeCode = dto.EmployeeCode,
                Name = dto.Name,
                PropertyValues = dto.Properties.Select(p => new EmployeePropertyValue
                {
                    PropertyId = p.PropertyId,
                    Value = p.Value
                }).ToList()
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Include navigation properties after saving
            var insertedEmployee = await _context.Employees
                .Include(e => e.PropertyValues)
                    .ThenInclude(pv => pv.Property)
                .FirstOrDefaultAsync(e => e.Id == employee.Id);

            var employeeDto = _mapper.Map<EmployeeDTO>(insertedEmployee);
            return Ok(employeeDto);
        }

        // Get All Employees
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _context.Employees
                .Include(e => e.PropertyValues)
                    .ThenInclude(pv => pv.Property)
                .ToListAsync();

            var employeeDtos = _mapper.Map<List<EmployeeDTO>>(employees);
            return Ok(employeeDtos);
        }
    }
    }
