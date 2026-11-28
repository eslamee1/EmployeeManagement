using System.Security.Claims;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize]
[Produces("application/json")]
public sealed class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IPayrollService _payrollService;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(
        IEmployeeService employeeService,
        IPayrollService payrollService,
        ILogger<EmployeesController> logger)
    {
        _employeeService = employeeService;
        _payrollService = payrollService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = nameof(UserRole.HR))]
    [ProducesResponseType(typeof(PagedResult<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<EmployeeDto>>> GetEmployees(
        [FromQuery] EmployeeQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _employeeService.GetEmployeesAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = nameof(UserRole.HR))]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id, CancellationToken cancellationToken)
    {
        var employee = await _employeeService.GetByIdAsync(id, cancellationToken);
        return Ok(employee);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.HR))]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee(
        [FromBody] EmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _employeeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetEmployeeById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(UserRole.HR))]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeDto>> UpdateEmployee(
        int id,
        [FromBody] EmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _employeeService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(UserRole.HR))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEmployee(int id, CancellationToken cancellationToken)
    {
        await _employeeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("departments")]
    [Authorize(Roles = nameof(UserRole.HR))]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetDepartments(CancellationToken cancellationToken)
    {
        var departments = await _employeeService.GetDepartmentsAsync(cancellationToken);
        return Ok(departments);
    }

    [HttpGet("{id:int}/payslip")]
    [ProducesResponseType(typeof(PayslipDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PayslipDto>> GetPayslip(
        int id,
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        if (!User.IsInRole(nameof(UserRole.HR)) && !OwnsEmployee(id))
        {
            _logger.LogWarning(
                "Payslip access denied for {Username} to employee {EmployeeId}.",
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name,
                id);
            return Forbid();
        }

        var payslip = await _payrollService.GeneratePayslipAsync(id, month, cancellationToken);
        return Ok(payslip);
    }

    private bool OwnsEmployee(int id)
    {
        var value = User.FindFirst("employeeId")?.Value;
        return int.TryParse(value, out var employeeId) && employeeId == id;
    }
}
