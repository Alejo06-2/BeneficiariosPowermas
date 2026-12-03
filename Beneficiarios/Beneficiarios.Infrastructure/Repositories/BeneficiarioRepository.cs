using System.Data;
using Beneficiarios.Application.Exceptions;
using Beneficiarios.Application.Interfaces;
using Beneficiarios.Domain.Entities;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Beneficiarios.Infrastructure.Repositories;

public sealed class BeneficiarioRepository(SqlConnectionFactory connectionFactory) : IBeneficiarioRepository
{
    public async Task<IReadOnlyList<Beneficiario>> ListarAsync(int? limite, int? antesDeId, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.Crear();
        var parametros = limite.HasValue || antesDeId.HasValue
            ? new { Limite = limite ?? 50, AntesDeId = antesDeId }
            : null;
        var filas = await connection.QueryAsync<BeneficiarioFila>(
            Comando("dbo.Beneficiario_Listar", parametros, cancellationToken));
        return filas.Select(fila => fila.AEntidad()).ToArray();
    }

    public async Task<Beneficiario?> ObtenerAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.Crear();
        var fila = await connection.QuerySingleOrDefaultAsync<BeneficiarioFila>(
            Comando("dbo.Beneficiario_Obtener", new { Id = id }, cancellationToken));
        return fila?.AEntidad();
    }

    public async Task<Beneficiario> CrearAsync(Beneficiario beneficiario, CancellationToken cancellationToken)
    {
        var resultado = await GuardarAsync("dbo.Beneficiario_Crear", beneficiario, false, cancellationToken);
        return resultado ?? throw new InvalidOperationException("El procedimiento de creación no devolvió el beneficiario.");
    }

    public Task<Beneficiario?> ActualizarAsync(Beneficiario beneficiario, CancellationToken cancellationToken) =>
        GuardarAsync("dbo.Beneficiario_Actualizar", beneficiario, true, cancellationToken);

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.Crear();
        var idEliminado = await connection.QuerySingleOrDefaultAsync<int?>(
            Comando("dbo.Beneficiario_Eliminar", new { Id = id }, cancellationToken));
        return idEliminado.HasValue;
    }

    private async Task<Beneficiario?> GuardarAsync(
        string procedimiento, Beneficiario beneficiario, bool incluirId, CancellationToken cancellationToken)
    {
        var parametros = new DynamicParameters();
        if (incluirId)
        {
            parametros.Add("Id", beneficiario.Id);
        }

        parametros.Add("Nombres", beneficiario.Nombres, DbType.AnsiString, size: 100);
        parametros.Add("Apellidos", beneficiario.Apellidos, DbType.AnsiString, size: 100);
        parametros.Add("DocumentoIdentidadId", beneficiario.DocumentoIdentidadId);
        parametros.Add("NumeroDocumento", beneficiario.NumeroDocumento, DbType.AnsiString, size: 20);
        parametros.Add("FechaNacimiento", beneficiario.FechaNacimiento.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parametros.Add("Sexo", beneficiario.Sexo.ToString(), DbType.AnsiStringFixedLength, size: 1);

        await using var connection = connectionFactory.Crear();
        try
        {
            var fila = await connection.QuerySingleOrDefaultAsync<BeneficiarioFila>(
                Comando(procedimiento, parametros, cancellationToken));
            return fila?.AEntidad();
        }
        catch (SqlException exception) when (exception.Number is 2601 or 2627)
        {
            throw new DocumentoDuplicadoException(exception);
        }
    }

    private static CommandDefinition Comando(string nombre, object? parametros, CancellationToken cancellationToken) =>
        new(nombre, parametros, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

    private sealed record BeneficiarioFila(
        int Id, string Nombres, string Apellidos, int DocumentoIdentidadId, string NumeroDocumento,
        DateTime FechaNacimiento, string Sexo)
    {
        public Beneficiario AEntidad() => new(
            Id, Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, DateOnly.FromDateTime(FechaNacimiento), Sexo[0]);
    }
}
