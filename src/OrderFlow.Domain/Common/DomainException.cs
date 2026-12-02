namespace OrderFlow.Domain.Common;

public class DomainException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public sealed class NotFoundException(string entity, object key)
    : DomainException("not_found", $"{entity} '{key}' was not found.");

public sealed class ConflictException(string message) : DomainException("conflict", message);
