using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeAnalyticsAPI.Data;
using EmployeeAnalyticsAPI.DTOs;
using EmployeeAnalyticsAPI.Models;

namespace EmployeeAnalyticsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(ApplicationDbContext context, ILogger<AnalyticsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("salary-extremes")]
        public async Task<ActionResult<IEnumerable<SalaryExtremeDto>>> GetSalaryExtremes()
        {
            try
            {
                var result = await _context.Departments
                    .Include(d => d.Employees)
                        .ThenInclude(e => e.Salary)
                    .Select(d => new SalaryExtremeDto
                    {
                        DepartmentName = d.Name,
                        HighestSalary = d.Employees
                            .Where(e => e.Salary != null)
                            .Max(e => e.Salary!.Amount),
                        LowestSalary = d.Employees
                            .Where(e => e.Salary != null)
                            .Min(e => e.Salary!.Amount),
                        EmployeeCount = d.Employees.Count
                    })
                    .AsNoTracking()
                    .ToListAsync();

                _logger.LogInformation("Salary extremes retrieved successfully");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving salary extremes");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("average-salary")]
        public async Task<ActionResult<AverageSalaryDto>> GetAverageSalary()
        {
            try
            {
                var averageSalary = await _context.Salaries
                    .Where(s => s.EffectiveTo == null)
                    .AverageAsync(s => s.Amount);

                var result = new AverageSalaryDto
                {
                    AverageSalary = Math.Round(averageSalary, 2)
                };

                _logger.LogInformation($"Average salary calculated: {result.AverageSalary}");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating average salary");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("top-department")]
        public async Task<ActionResult<TopDepartmentDto>> GetTopDepartment()
        {
            try
            {
                var result = await _context.Departments
                    .Select(d => new TopDepartmentDto
                    {
                        DepartmentName = d.Name,
                        EmployeeCount = d.Employees.Count
                    })
                    .OrderByDescending(x => x.EmployeeCount)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (result == null)
                    return NotFound("No departments found");

                _logger.LogInformation($"Top department: {result.DepartmentName} with {result.EmployeeCount} employees");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finding top department");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}