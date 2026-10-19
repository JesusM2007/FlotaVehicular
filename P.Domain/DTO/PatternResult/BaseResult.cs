namespace P.Domain.DTO.PatternResult;

public abstract class BaseResult
{
    public bool IsSuccess { get; set; }
    public int Status { get; set; }
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Codigo { get; set; } = "OK";
    public string Mensaje => Detail;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string TraceId { get; set; } = "";
    public IReadOnlyDictionary<string, string[]>? Errores { get; set; }
}
