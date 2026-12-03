namespace Beneficiarios.Domain.Entities;

public sealed record Beneficiario(
    int Id,
    string Nombres,
    string Apellidos,
    int DocumentoIdentidadId,
    string NumeroDocumento,
    DateOnly FechaNacimiento,
    char Sexo);
