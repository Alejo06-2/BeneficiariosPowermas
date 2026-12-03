using Beneficiarios.Domain.Entities;

namespace Beneficiarios.Application.Interfaces;

public interface IBeneficiarioRepository
{
    Task<IReadOnlyList<Beneficiario>> ListarAsync(int? limite, int? antesDeId, CancellationToken cancellationToken);
    Task<Beneficiario?> ObtenerAsync(int id, CancellationToken cancellationToken);
    Task<Beneficiario> CrearAsync(Beneficiario beneficiario, CancellationToken cancellationToken);
    Task<Beneficiario?> ActualizarAsync(Beneficiario beneficiario, CancellationToken cancellationToken);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken);
}
