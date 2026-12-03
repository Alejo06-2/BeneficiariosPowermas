using Beneficiarios.Application.Exceptions;
using Beneficiarios.Application.Interfaces;
using Beneficiarios.Domain.Entities;

namespace Beneficiarios.Application.Services;

public sealed class BeneficiarioService(IBeneficiarioRepository beneficiarios, IDocumentoIdentidadRepository documentos)
{
    public async Task<Beneficiario> CrearAsync(Beneficiario beneficiario, CancellationToken cancellationToken)
    {
        await ValidarAsync(beneficiario, cancellationToken);
        return await beneficiarios.CrearAsync(beneficiario, cancellationToken);
    }

    public async Task<Beneficiario?> ActualizarAsync(Beneficiario beneficiario, CancellationToken cancellationToken)
    {
        await ValidarAsync(beneficiario, cancellationToken);
        return await beneficiarios.ActualizarAsync(beneficiario, cancellationToken);
    }

    private async Task ValidarAsync(Beneficiario beneficiario, CancellationToken cancellationToken)
    {
        if (beneficiario.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new BeneficiarioInvalidoException("fechaNacimiento", "La fecha de nacimiento no puede ser futura.");
        }

        var documento = await documentos.ObtenerAsync(beneficiario.DocumentoIdentidadId, cancellationToken);

        if (documento is null || !documento.Activo)
        {
            throw new BeneficiarioInvalidoException("documentoIdentidadId", "Selecciona un tipo de documento activo.");
        }

        if (!documento.AceptaNumero(beneficiario.NumeroDocumento))
        {
            var unidad = documento.SoloNumeros ? "dígitos" : "caracteres";
            throw new BeneficiarioInvalidoException("numeroDocumento", $"El número de documento debe tener {documento.Longitud} {unidad}.");
        }
    }
}
