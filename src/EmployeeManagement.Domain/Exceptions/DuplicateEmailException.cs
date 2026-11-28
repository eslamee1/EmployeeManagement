namespace EmployeeManagement.Domain.Exceptions;

public sealed class DuplicateEmailException : DomainException
{
    public string Email { get; }

    public DuplicateEmailException(string email)
        : base($"An employee with the email '{email}' already exists.")
    {
        Email = email;
    }
}
