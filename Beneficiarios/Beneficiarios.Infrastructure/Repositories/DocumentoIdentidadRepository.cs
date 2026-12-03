using System.Data;
using Beneficiarios.Application.Interfaces;
using Beneficiarios.Domain.Entities;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Beneficiarios.Infrastructure.Repositories;

public sealed class DocumentoIdentidadRepository(string connectionString) : IDocumentoIdentidadRepository
{
    public async Task<IReadOnlyList<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            "dbo.DocumentoIdentidad_ListarActivos",
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return (await connection.QueryAsync<DocumentoIdentidad>(command)).AsList();
    }
}
