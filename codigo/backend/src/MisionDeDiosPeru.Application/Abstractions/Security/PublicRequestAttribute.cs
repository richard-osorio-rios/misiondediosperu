namespace MisionDeDiosPeru.Application.Abstractions.Security;

/// <summary>
/// Marca explícita para los pocos casos de uso públicos (por ejemplo, enviar el
/// formulario de patrocinio o leer una campaña publicada). Debe ser una decisión consciente.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class PublicRequestAttribute : Attribute
{
}
