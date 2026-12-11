namespace Nexus.Domain.Common;

/// <summary>
/// Violación de una regla de negocio o de un invariante del dominio.
/// </summary>
/// <remarks>
/// <see cref="Code"/> es un identificador estable (p. ej. <c>student.max_subjects_exceeded</c>)
/// que los clientes pueden usar para reaccionar a errores concretos sin depender del texto del mensaje.
/// </remarks>
public sealed class DomainException : Exception
{
    public DomainException(string code, string message)
        : base(message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        Code = code;
    }

    public string Code { get; }
}