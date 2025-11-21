namespace WebApplication1.Models;

public class CreateTablesResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TablesCreated { get; set; }
    public List<string> Errors { get; set; } = new();
}
