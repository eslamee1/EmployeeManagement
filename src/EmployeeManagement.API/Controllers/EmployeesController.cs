using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

/// <summary>
/// Employee CRUD, search/filtering and payslip generation.
/// Controllers stay thin: validation and business rules live in the application layer.
/// </summary>
[ApiController]
[Route("api/employees")]
[Produces("application/json")]
public sealed class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IPayrollService _payrollService;

    public EmployeesController(IEmployeeService employeeService, IPayrollService payrollService)
    {
        _employeeService = employeeService;
        _payrollService = payrollService;
    }

    /// <summary>Returns a page of employees with optional name search, department and status filters.</summary>
    /// <param name="query">Pagination and filter parameters.</param>
    /// <response code="200">The requested page of employees.</response>
    /// <response code="400">Page number or page size is out of range.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<EmployeeDto>>> GetEmployees(
        [FromQuery] EmployeeQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _employeeService.GetEmployeesAsync(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>Returns a single employee by id.</summary>
    /// <response code="200">The employee.</response>
    /// <response code="404">No employee exists with that id.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id, CancellationToken cancellationToken)
    {
        var employee = await _employeeService.GetByIdAsync(id, cancellationToken);
        return Ok(employee);
    }

    /// <summary>Creates an employee.</summary>
    /// <response code="201">The employee was created.</response>
    /// <response code="400">The payload failed validation.</response>
    /// <response code="409">Another employee already uses the email address.</response>
    [HttpPost]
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

    /// <summary>Updates an existing employee.</summary>
    /// <response code="200">The updated employee.</response>
    /// <response code="400">The payload failed validation.</response>
    /// <response code="404">No employee exists with that id.</response>
    /// <response code="409">Another employee already uses the email address.</response>
    [HttpPut("{id:int}")]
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

    /// <summary>Deletes an employee.</summary>
    /// <response code="204">The employee was deleted.</response>
    /// <response code="404">No employee exists with that id.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEmployee(int id, CancellationToken cancellationToken)
    {
        await _employeeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>Lists the distinct departments, used to populate the frontend filter.</summary>
    [HttpGet("departments")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetDepartments(CancellationToken cancellationToken)
    {
        var departments = await _employeeService.GetDepartmentsAsync(cancellationToken);
        return Ok(departments);
    }

    /// <summary>Generates the monthly payslip for an employee.</summary>
    /// <param name="id">Employee id.</param>
    /// <param name="month">Payroll month in yyyy-MM format, for example 2026-03.</param>
    /// <response code="200">The itemised payslip.</response>
    /// <response code="400">The month format is invalid.</response>
    /// <response code="404">No employee exists with that id.</response>
    /// <response code="409">The employee is inactive.</response>
    /// <response code="500">The payroll configuration is invalid.</response>
    [HttpGet("{id:int}/payslip")]
    [ProducesResponseType(typeof(PayslipDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PayslipDto>> GetPayslip(
        int id,
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        var payslip = await _payrollService.GeneratePayslipAsync(id, month, cancellationToken);
        return Ok(payslip);
    }
}
