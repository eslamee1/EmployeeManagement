using System.Security.Claims;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "HR")]
[Produces("application/json")]
public sealed class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    public AdminController(IAdminService adminService) => _adminService = adminService;

    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserListItemDto>>> GetUsers(CancellationToken ct) =>
        Ok(await _adminService.GetUsersAsync(ct));

    [HttpGet("users/{id:int}")]
    public async Task<ActionResult<UserDetailDto>> GetUser(int id, CancellationToken ct) =>
        Ok(await _adminService.GetUserAsync(id, ct));

    [HttpPost("users")]
    public async Task<ActionResult<UserDetailDto>> CreateUser([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var (actorId, actorName) = GetActor();
        var created = await _adminService.CreateUserAsync(request, actorId, actorName, ct);
        return CreatedAtAction(nameof(GetUser), new { id = created.Id }, created);
    }

    [HttpPut("users/{id:int}")]
    public async Task<ActionResult<UserDetailDto>> UpdateUser(int id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var (actorId, actorName) = GetActor();
        return Ok(await _adminService.UpdateUserAsync(id, request, actorId, actorName, ct));
    }

    [HttpGet("roles")]
    public async Task<ActionResult<IReadOnlyList<RoleDto>>> GetRoles(CancellationToken ct) =>
        Ok(await _adminService.GetRolesAsync(ct));

    [HttpGet("permissions")]
    public async Task<ActionResult<IReadOnlyList<PermissionDto>>> GetPermissions(CancellationToken ct) =>
        Ok(await _adminService.GetPermissionsAsync(ct));

    [HttpGet("activity")]
    public async Task<ActionResult<IReadOnlyList<UserActivityLogDto>>> GetActivity([FromQuery] int take = 100, CancellationToken ct = default) =>
        Ok(await _adminService.GetActivityLogsAsync(take, ct));

    private (int id, string username) GetActor()
    {
        var id = int.TryParse(User.FindFirstValue("uid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : 0;
        var name = User.FindFirstValue("username") ?? User.Identity?.Name ?? "system";
        return (id, name);
    }
}
