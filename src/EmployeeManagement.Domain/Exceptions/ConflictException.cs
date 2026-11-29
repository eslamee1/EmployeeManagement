namespace EmployeeManagement.Domain.Exceptions;

public sealed class ConflictException : DomainException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ConflictException(string message, IReadOnlyDictionary<string, string[]>? errors = null)
        : base(message)
    {
        Errors = errors ?? new Dictionary<string, string[]>();
    }
}
