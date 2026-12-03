using System.ComponentModel.DataAnnotations;
using Beneficiarios.Domain.Entities;

namespace Beneficiarios.Contracts;

public sealed class GuardarBeneficiarioRequest
{
    [Required(ErrorMessage = "Ingresa los nombres.")]
    [StringLength(100, ErrorMessage = "Los nombres admiten hasta 100 caracteres.")]
    public string Nombres { get; init; } = string.Empty;

    [Required(ErrorMessage = "Ingresa los apellidos.")]
    [StringLength(100, ErrorMessage = "Los apellidos admiten hasta 100 caracteres.")]
    public string Apellidos { get; init; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tipo de documento.")]
    public int DocumentoIdentidadId { get; init; }

    [Required(ErrorMessage = "Ingresa el número de documento.")]
    [StringLength(20, ErrorMessage = "El número de documento admite hasta 20 caracteres.")]
    public string NumeroDocumento { get; init; } = string.Empty;

    [Required(ErrorMessage = "Ingresa la fecha de nacimiento.")]
    public DateOnly? FechaNacimiento { get; init; }

    [Required(ErrorMessage = "Selecciona el sexo.")]
    [RegularExpression("[MF]", ErrorMessage = "Selecciona M o F.")]
    public string Sexo { get; init; } = string.Empty;

    public Beneficiario AEntidad(int id) => new(
        id, Nombres.Trim(), Apellidos.Trim(), DocumentoIdentidadId, NumeroDocumento.Trim(), FechaNacimiento!.Value, Sexo[0]);
}
