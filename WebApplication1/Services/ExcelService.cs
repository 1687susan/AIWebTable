using OfficeOpenXml;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ExcelService
{
    public ExcelService()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public Task<List<TableDefinition>> ParseExcelFileAsync(Stream fileStream)
    {
        return Task.Run(() =>
        {
            var tables = new List<TableDefinition>();
        
            using var package = new ExcelPackage(fileStream);
        
        foreach (var worksheet in package.Workbook.Worksheets)
        {
            var table = ParseWorksheet(worksheet);
            if (table != null)
            {
                tables.Add(table);
            }
        }
        
            return tables;
        });
    }

    private TableDefinition? ParseWorksheet(ExcelWorksheet worksheet)
    {
        if (worksheet.Dimension == null) return null;

        var table = new TableDefinition
        {
            TableName = SanitizeTableName(worksheet.Name)
        };

        try
        {
            // 讀取欄位定義 (假設第一行是標題)
            int rowCount = worksheet.Dimension.Rows;
            int colCount = worksheet.Dimension.Columns;

            // 第一行：欄位名稱
            // 第二行：資料型別
            // 第三行：是否可為 NULL (Y/N)
            // 第四行：是否為主鍵 (Y/N)
            // 第五行以後：外鍵定義 (選填)

            if (rowCount < 4)
            {
                throw new InvalidOperationException(
                    $"工作表 [{worksheet.Name}] 格式不正確。至少需要 4 行：" +
                    $"第1行=欄位名稱、第2行=資料型別、第3行=是否NULL、第4行=是否主鍵");
            }

            for (int col = 1; col <= colCount; col++)
            {
                var columnName = worksheet.Cells[1, col].Value?.ToString()?.Trim();
                if (string.IsNullOrEmpty(columnName)) continue;

                var dataType = worksheet.Cells[2, col].Value?.ToString()?.Trim()?.ToUpper() ?? "NVARCHAR(MAX)";
                
                // 除錯日誌
                Console.WriteLine($"工作表 [{worksheet.Name}] 第 {col} 欄: 名稱=[{columnName}], 資料型別=[{dataType}]");
                
                // 移除可能的多餘空格和特殊字元
                dataType = System.Text.RegularExpressions.Regex.Replace(dataType, @"\s+", " ").Trim();
                
                // 驗證資料型別
                if (string.IsNullOrEmpty(dataType) || dataType.Length < 3)
                {
                    throw new InvalidOperationException(
                        $"工作表 [{worksheet.Name}] 欄位 [{columnName}] 的資料型別無效。" +
                        $"請確認第 2 行是 SQL Server 資料型別（如 INT, NVARCHAR(100), DATETIME 等）");
                }
                
                var isNullable = worksheet.Cells[3, col].Value?.ToString()?.Trim()?.ToUpper() == "Y";
                var isPrimaryKey = worksheet.Cells[4, col].Value?.ToString()?.Trim()?.ToUpper() == "Y";

                table.Columns.Add(new ColumnDefinition
                {
                    ColumnName = SanitizeColumnName(columnName),
                    DataType = dataType.ToUpper(),
                    IsNullable = isNullable,
                    IsPrimaryKey = isPrimaryKey
                });

                // 檢查外鍵定義 (第5行格式: ReferencedTable.ReferencedColumn)
                if (rowCount >= 5)
                {
                    var fkDefinition = worksheet.Cells[5, col].Value?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(fkDefinition) && fkDefinition.Contains('.'))
                    {
                        var parts = fkDefinition.Split('.');
                        if (parts.Length == 2)
                        {
                            table.ForeignKeys.Add(new ForeignKeyDefinition
                            {
                                ColumnName = SanitizeColumnName(columnName),
                                ReferencedTable = SanitizeTableName(parts[0]),
                                ReferencedColumn = SanitizeColumnName(parts[1])
                            });
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"解析工作表 [{worksheet.Name}] 時發生錯誤: {ex.Message}", ex);
        }

        return table.Columns.Count > 0 ? table : null;
    }

    private string SanitizeTableName(string name)
    {
        return name.Replace(" ", "").Replace("-", "_");
    }

    private string SanitizeColumnName(string name)
    {
        return name.Replace(" ", "").Replace("-", "_");
    }
}
