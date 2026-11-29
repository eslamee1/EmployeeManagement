namespace EmployeeManagement.Domain.Entities;

public sealed class UserActivityLog
{
    public int Id { get; private set; }

    public int? UserId { get; private set; }

    public string Username { get; private set; } = string.Empty;

    public string Action { get; private set; } = string.Empty;

    public string EntityType { get; private set; } = string.Empty;

    public string EntityId { get; private set; } = string.Empty;

    public string Details { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public AppUser? User { get; private set; }

    private UserActivityLog()
    {
    }

    public UserActivityLog(int? userId, string username, string action, string entityType, string entityId, string details, DateTime utcNow)
    {
        UserId = userId;
        Username = username;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Details = details;
        CreatedAtUtc = utcNow;
    }
}