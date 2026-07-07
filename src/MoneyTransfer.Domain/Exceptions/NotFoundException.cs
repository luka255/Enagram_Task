namespace MoneyTransfer.Domain.Exceptions;

/// <summary>Thrown when a requested entity cannot be found.</summary>
public sealed class NotFoundException(string message) : DomainException(message)
{
    public NotFoundException(string entityName, object key)
        : this($"'{entityName}' with id '{key}' was not found.") { }
}
