namespace MoneyTransfer.Domain.Exceptions;

/// <summary>Base class for all domain-layer business rule violations.</summary>
public class DomainException(string message) : Exception(message);
