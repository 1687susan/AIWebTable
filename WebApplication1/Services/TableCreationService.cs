using Microsoft.Data.SqlClient;
using System.Text;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class TableCreationService
{
    private readonly ILogger<TableCreationService> _logger;

    public TableCreationService(ILogger<TableCreationService> logger)
    {
        _logger = logger;
    }

    public async Task<CreateTablesResponse> CreateTablesAsync(
        string connectionString, 
        List<TableDefinition> tables, 
        string schemaName)
    {
        var response = new CreateTablesResponse();
        var createdTables = 0;

        try
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // 確保 Schema 存在
            await EnsureSchemaExistsAsync(connection, schemaName);

            // 第一階段：建立所有資料表（不含外鍵）
            foreach (var table in tables)
            {
                try
                {
                    await CreateTableWithoutForeignKeysAsync(connection, table, schemaName);
                    createdTables++;
                    _logger.LogInformation($"已建立資料表: [{schemaName}].[{table.TableName}]");
                }
                catch (SqlException ex)
                {
                    var errorMsg = $"無法建立 Table [{table.TableName}]: {ex.Message}";
                    response.Errors.Add(errorMsg);
                    _logger.LogError(ex, errorMsg);
                }
            }

            // 第二階段：新增外鍵約束
            foreach (var table in tables)
            {
                if (table.ForeignKeys.Count > 0)
                {
                    try
                    {
                        await AddForeignKeysAsync(connection, table, schemaName);
                        _logger.LogInformation($"已新增外鍵至資料表: [{schemaName}].[{table.TableName}]");
                    }
                    catch (SqlException ex)
                    {
                        var errorMsg = $"無法新增外鍵至 Table [{table.TableName}]: {ex.Message}";
                        response.Errors.Add(errorMsg);
                        _logger.LogError(ex, errorMsg);
                    }
                }
            }

            response.Success = response.Errors.Count == 0;
            response.TablesCreated = createdTables;
            
            if (response.Success)
            {
                response.Message = $"🟢 成功: 資料庫 Schema 建立成功！共建立 {createdTables} 個 Table。";
            }
            else
            {
                response.Message = "🔴 失敗: 建立失敗，請查看錯誤日誌。";
            }
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = "🔴 失敗: 建立失敗，請查看錯誤日誌。";
            response.Errors.Add($"執行失敗: {ex.Message}");
            _logger.LogError(ex, "建立資料表時發生錯誤");
        }

        return response;
    }

    private async Task EnsureSchemaExistsAsync(SqlConnection connection, string schemaName)
    {
        if (schemaName.Equals("dbo", StringComparison.OrdinalIgnoreCase))
            return;

        var sql = $"""
            IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = @SchemaName)
            BEGIN
                EXEC('CREATE SCHEMA [{schemaName}]')
            END
            """;

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@SchemaName", schemaName);
        await command.ExecuteNonQueryAsync();
    }

    private async Task CreateTableWithoutForeignKeysAsync(
        SqlConnection connection, 
        TableDefinition table, 
        string schemaName)
    {
        // 檢查資料表是否已存在
        var checkSql = @"
            SELECT COUNT(*) 
            FROM INFORMATION_SCHEMA.TABLES 
            WHERE TABLE_SCHEMA = @SchemaName AND TABLE_NAME = @TableName";
        
        using (var checkCmd = new SqlCommand(checkSql, connection))
        {
            checkCmd.Parameters.AddWithValue("@SchemaName", schemaName);
            checkCmd.Parameters.AddWithValue("@TableName", table.TableName);
            var result = await checkCmd.ExecuteScalarAsync();
            var exists = result != null && (int)result > 0;
            
            if (exists)
            {
                throw new InvalidOperationException($"資料表 [{schemaName}].[{table.TableName}] 已存在");
            }
        }

        var sql = new StringBuilder();
        sql.AppendLine($"CREATE TABLE [{schemaName}].[{table.TableName}] (");

        var columnDefinitions = new List<string>();

        foreach (var column in table.Columns)
        {
            var columnDef = new StringBuilder();
            columnDef.Append($"    [{column.ColumnName}] {column.DataType}");
            
            if (!column.IsNullable)
            {
                columnDef.Append(" NOT NULL");
            }
            else
            {
                columnDef.Append(" NULL");
            }

            columnDefinitions.Add(columnDef.ToString());
        }

        // 新增主鍵約束
        var primaryKeys = table.Columns.Where(c => c.IsPrimaryKey).ToList();
        if (primaryKeys.Count > 0)
        {
            var pkColumns = string.Join(", ", primaryKeys.Select(pk => $"[{pk.ColumnName}]"));
            columnDefinitions.Add($"    CONSTRAINT [PK_{table.TableName}] PRIMARY KEY ({pkColumns})");
        }

        sql.AppendLine(string.Join(",\n", columnDefinitions));
        sql.AppendLine(")");

        var sqlStatement = sql.ToString();
        _logger.LogInformation($"執行 SQL: {sqlStatement}");

        using var command = new SqlCommand(sqlStatement, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task AddForeignKeysAsync(
        SqlConnection connection, 
        TableDefinition table, 
        string schemaName)
    {
        foreach (var fk in table.ForeignKeys)
        {
            var fkName = $"FK_{table.TableName}_{fk.ColumnName}_{fk.ReferencedTable}";
            
            var sql = $"""
                ALTER TABLE [{schemaName}].[{table.TableName}]
                ADD CONSTRAINT [{fkName}]
                FOREIGN KEY ([{fk.ColumnName}])
                REFERENCES [{schemaName}].[{fk.ReferencedTable}] ([{fk.ReferencedColumn}]);
                """;

            try
            {
                using var command = new SqlCommand(sql, connection);
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                // 提供更詳細的錯誤訊息
                throw new InvalidOperationException(
                    $"無法建立 Table [{table.TableName}]，因為外鍵 [{fk.ColumnName}] 參考的 Table [{fk.ReferencedTable}] 欄位 [{fk.ReferencedColumn}] 可能不存在或型別不符。原始錯誤: {ex.Message}", ex);
            }
        }
    }
}
