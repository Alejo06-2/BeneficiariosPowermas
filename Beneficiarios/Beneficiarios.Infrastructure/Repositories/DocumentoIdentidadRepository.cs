using System.Data;
using Beneficiarios.Application.Interfaces;
using Beneficiarios.Domain.Entities;
using Dapper;

namespace Beneficiarios.Infrastructure.Repositories;

public sealed class DocumentoIdentidadRepository(SqlConnectionFactory connectionFactory) : IDocumentoIdentidadRepository
{
    public async Task<IReadOnlyList<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.Crear();

        var command = new CommandDefinition(
            "dbo.DocumentoIdentidad_ListarActivos",
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return (await connection.QueryAsync<DocumentoIdentidad>(command)).AsList();
    }

    public async Task<DocumentoIdentidad?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.Crear();
        var command = new CommandDefinition(
            "dbo.DocumentoIdentidad_Obtener",
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<DocumentoIdentidad>(command);
    }
}
