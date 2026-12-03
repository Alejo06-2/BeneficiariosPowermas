namespace Beneficiarios.Application.Exceptions;

public sealed class BeneficiarioInvalidoException(string campo, string mensaje) : Exception(mensaje)
{
    public string Campo { get; } = campo;
}
