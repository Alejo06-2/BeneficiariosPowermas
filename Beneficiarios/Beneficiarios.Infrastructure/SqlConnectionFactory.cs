using Microsoft.Data.SqlClient;

namespace Beneficiarios.Infrastructure;

public sealed class SqlConnectionFactory(string connectionString)
{
    public SqlConnection Crear() => new(connectionString);
}
