namespace Nexus.Application.Common.Exceptions;

/// <summary>
/// La operación entra en conflicto con el estado actual de los datos
/// (registro duplicado, modificación concurrente, etc.).
/// </summary>
public sealed class ConflictException : Exception
{
    public ConflictException(string message)
        : base(message)
    {
    }

    public ConflictException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}