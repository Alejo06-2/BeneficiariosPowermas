using Beneficiarios.Domain.Entities;

namespace Beneficiarios.Application.Interfaces;

public interface IDocumentoIdentidadRepository
{
    Task<IReadOnlyList<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken);
    Task<DocumentoIdentidad?> ObtenerAsync(int id, CancellationToken cancellationToken);
}
