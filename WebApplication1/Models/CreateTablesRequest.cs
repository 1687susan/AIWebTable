namespace WebApplication1.Models;

public class CreateTablesRequest
{
    public string ConnectionString { get; set; } = string.Empty;
    public string SchemaName { get; set; } = "dbo";
    public string FileName { get; set; } = string.Empty;
}
