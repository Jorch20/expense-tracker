using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ExpenseTracker.Infrastructure.Persistence;

public class SqlConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;
    }

    public SqlConnection Create()
    {
        return new SqlConnection(_connectionString);
    }
}