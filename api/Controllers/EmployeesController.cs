using System;
using api.Data;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly ApplicationDBContext _dbContext;
    public EmployeesController(ApplicationDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public IActionResult GetAllEmployees()
    {
        var employees = _dbContext.Employees.ToList();
        return Ok(employees);
    }

    [HttpGet("{id}")]
    public IActionResult GetEmployeeById(int id)
    {
        var employee = _dbContext.Employees.FirstOrDefault(e => e.Id == id);
        if (employee == null)
        {
            return NotFound();
        }
        return Ok(employee);
    }
    [HttpPost]
    public IActionResult CreateEmployee(Employees employee)
    {
        _dbContext.Employees.Add(employee);
        _dbContext.SaveChanges();
        return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateEmployee(int id, Employees updatedEmployee)
    {
        var employee = _dbContext.Employees.FirstOrDefault(e => e.Id == id);
        if (employee == null)
        {
            return NotFound();
        }

        employee.Name = updatedEmployee.Name;
        employee.Position = updatedEmployee.Position;
        employee.Salary = updatedEmployee.Salary;
        employee.HireDate = updatedEmployee.HireDate;
        employee.Department = updatedEmployee.Department;

        _dbContext.SaveChanges();
        var message = $"Employee with ID {employee.Id} updated successfully.";
        return Ok(message);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteEmployee(int id)
    {
        var employee = _dbContext.Employees.FirstOrDefault(e => e.Id == id);
        if (employee == null)
        {
            return NotFound();
        }

        _dbContext.Employees.Remove(employee);
        _dbContext.SaveChanges();
        var message = $"Employee with ID {employee.Id} deleted successfully.";
        return Ok(message);
    }
}
