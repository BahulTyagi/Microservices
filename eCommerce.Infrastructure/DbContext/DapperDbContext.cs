
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace eCommerce.Infrastructure.DbContext;

public class DapperDbContext
{
    private readonly IConfiguration _configuration;
    private readonly IDbConnection? _connection;
    public IDbConnection DbConnection { get; }

    public DapperDbContext(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
       
        string? connectionString = _configuration.GetConnectionString("PostgreSqlConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        connectionString.Replace("$POSTGRES_HOST", Environment.GetEnvironmentVariable("POSTGRES_HOST")).Replace("$POSTGRES_PASSWORD", Environment.GetEnvironmentVariable("POSTGRES_PASSWORD"));
        //_connection=new NpgsqlConnection(connectionString);
        DbConnection =new NpgsqlConnection(connectionString);

        // Initialize the database connection here
        // For example, using Npgsql for PostgreSQL:
        // var connectionString = "Host=my_host;Database=my_db;Username=my_user;Password=my_pw";
        // Connection = new NpgsqlConnection(connectionString);
    }
    // Example property for a database connection
    // public NpgsqlConnection Connection { get; private set; }
    // Add methods to manage database operations, e.g., OpenConnection, CloseConnection, etc.
}
