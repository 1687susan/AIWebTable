using WebApplication1.Models;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// 註冊服務
builder.Services.AddSingleton<ExcelService>();
builder.Services.AddSingleton<SqlConnectionService>();
builder.Services.AddScoped<TableCreationService>();

// 新增 CORS 支援
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();
app.UseStaticFiles();

// 用於儲存上傳的檔案
var uploadedFiles = new Dictionary<string, List<TableDefinition>>();

// API: 上傳 Excel 檔案
app.MapPost("/api/upload-excel", async (IFormFile file, ExcelService excelService) =>
{
    if (file == null || file.Length == 0)
    {
        return Results.BadRequest(new { error = "請選擇一個 Excel 檔案" });
    }

    if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new { error = "只支援 .xlsx 格式的檔案" });
    }

    try
    {
        using var stream = file.OpenReadStream();
        var tables = await excelService.ParseExcelFileAsync(stream);

        if (tables.Count == 0)
        {
            return Results.BadRequest(new { error = "Excel 檔案中沒有找到有效的資料表定義" });
        }

        var fileName = Guid.NewGuid().ToString();
        uploadedFiles[fileName] = tables;

        return Results.Ok(new
        {
            fileName,
            tableCount = tables.Count,
            tables = tables.Select(t => new
            {
                t.TableName,
                columnCount = t.Columns.Count,
                foreignKeyCount = t.ForeignKeys.Count
            })
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = $"解析 Excel 檔案時發生錯誤: {ex.Message}" });
    }
}).DisableAntiforgery();

// API: 測試資料庫連線
app.MapPost("/api/test-connection", async (ConnectionRequest request, SqlConnectionService sqlService) =>
{
    try
    {
        var connectionString = sqlService.BuildConnectionString(
            request.Server,
            request.Database,
            request.UserId,
            request.Password,
            request.IntegratedSecurity
        );

        var (success, message) = await sqlService.TestConnectionAsync(connectionString);

        return success
            ? Results.Ok(new { success = true, message, connectionString })
            : Results.BadRequest(new { success = false, message });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, message = $"連線測試失敗: {ex.Message}" });
    }
});

// API: 建立資料表
app.MapPost("/api/create-tables", async (
    CreateTablesRequest request,
    TableCreationService tableService) =>
{
    try
    {
        if (!uploadedFiles.ContainsKey(request.FileName))
        {
            return Results.BadRequest(new { error = "找不到上傳的檔案，請重新上傳" });
        }

        var tables = uploadedFiles[request.FileName];
        var response = await tableService.CreateTablesAsync(
            request.ConnectionString,
            tables,
            request.SchemaName
        );

        // 清理已處理的檔案
        uploadedFiles.Remove(request.FileName);

        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new
        {
            success = false,
            message = "🔴 失敗: 建立失敗，請查看錯誤日誌。",
            errors = new[] { $"執行失敗: {ex.Message}" }
        });
    }
});

app.MapFallbackToFile("index.html");

app.Run();
