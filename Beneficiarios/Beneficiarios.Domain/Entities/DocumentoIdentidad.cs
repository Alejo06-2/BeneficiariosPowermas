namespace Beneficiarios.Domain.Entities;

public sealed record DocumentoIdentidad(
    int Id,
    string Nombre,
    string Abreviatura,
    string Pais,
    int Longitud,
    bool SoloNumeros,
    bool Activo)
{
    public bool AceptaNumero(string numero)
    {
        return numero.Length == Longitud && (!SoloNumeros || numero.All(char.IsAsciiDigit));
    }
}
