using EMS.API.Data;
using Microsoft.EntityFrameworkCore;
using EMS.API.DTOs;
using EMS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize] // All endpoints require login
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly EmployeeService _service;

    public EmployeesController(EmployeeService service, AppDbContext db)
    {
        _db=db; _service = service;
    }

    // GET ALL (Pagination + Filter + Search + Sort)
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] EmployeeQueryParams query)
    {
        var result = await _service.GetAllAsync(query);
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var emp = await _service.GetByIdAsync(id);

        if (emp == null)
            return NotFound();

        return Ok(emp);
    }

    // CREATE (Admin Only)
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(EmployeeRequestDto dto)
    {
        Normalize(dto);
        bool success;
        try {success=await _service.CreateAsync(dto);} catch(DbUpdateException){success=false;}

        if (!success)
            return Conflict(new { message = "Email already exists" });

        return Ok(new { message = "Employee created successfully" });
    }

    // UPDATE (Admin Only)
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, EmployeeRequestDto dto)
    {
        Normalize(dto);
        if(!await _db.Employees.AnyAsync(e=>e.Id==id))return NotFound();
        bool success;
        try {success=await _service.UpdateAsync(id,dto);} catch(DbUpdateException){success=false;}

        if (!success)
            return Conflict(new { message = "Email already exists" });

        return Ok(new { message = "Employee updated successfully" });
    }

    // DELETE (Admin Only)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.DeleteAsync(id);

        if (!success)
            return NotFound();

        return Ok(new { message = "Employee deleted successfully" });
    }

    // DASHBOARD API 
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var data = await BuildDashboardAsync();
        return Ok(data);
    }

    static void Normalize(EmployeeRequestDto dto){
        dto.Email=dto.Email.Trim().ToLowerInvariant();
        dto.FirstName=dto.FirstName.Trim();dto.LastName=dto.LastName.Trim();
        dto.Department=dto.Department.Trim();dto.Designation=dto.Designation.Trim();
        dto.Salary=Math.Round(dto.Salary,2);
    }
    private async Task<DashboardDto> BuildDashboardAsync()
    {
        var totals=await _db.Employees.GroupBy(e=>e.Department)
            .Select(g=>new {Name=g.Key,Count=g.Count(),Active=g.Count(x=>x.Status=="Active")}).ToListAsync();
        var recent=await _db.Employees.OrderByDescending(e=>e.Id).Take(5).ToListAsync();
        return new DashboardDto{
            Total=totals.Sum(g=>g.Count),Active=totals.Sum(g=>g.Active),Inactive=totals.Sum(g=>g.Count-g.Active),
            Departments=totals.Count,DepartmentBreakdown=totals.ToDictionary(g=>g.Name,g=>g.Count),
            RecentEmployees=recent.Select(e=>new EmployeeResponseDto{Id=e.Id,FullName=e.FirstName+" "+e.LastName,
              FirstName=e.FirstName,LastName=e.LastName,Email=e.Email,Phone=e.Phone,Department=e.Department,
              Designation=e.Designation,Salary=e.Salary,JoinDate=e.JoinDate,Status=e.Status}).ToList()
        };
    }
}
