using Microsoft.Data.SqlClient;

namespace WebApplication1.Services;

public class SqlConnectionService
{
    public async Task<(bool Success, string Message)> TestConnectionAsync(string connectionString)
    {
        try
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            return (true, "連線成功！");
        }
        catch (SqlException ex)
        {
            return (false, $"SQL 連線失敗: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (false, $"連線失敗: {ex.Message}");
        }
    }

    public string BuildConnectionString(string server, string database, string userId, string password, bool integratedSecurity)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            IntegratedSecurity = integratedSecurity,
            TrustServerCertificate = true,
            Encrypt = true
        };

        if (!integratedSecurity)
        {
            builder.UserID = userId;
            builder.Password = password;
        }

        return builder.ConnectionString;
    }
}
