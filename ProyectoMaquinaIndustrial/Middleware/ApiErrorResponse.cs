using System.Text.Json.Serialization;

namespace ProyectoMaquinaIndustrial.Middleware;

/// <summary>
/// Formato de respuesta de error de la API. Es el MISMO para cualquier fallo,
/// para que el cliente siempre lea los mismos cuatro campos.
/// </summary>
/// <remarks>
/// Los casos de negocio (400 / 404 / 409) los devuelve el servicio de Application
/// mediante Result&lt;T&gt;. Esta clase cubre el error no controlado (500).
/// </remarks>
public sealed class ApiErrorResponse
{
    /// <summary>Codigo de error estable del API (no es el codigo HTTP).</summary>
    [JsonPropertyName("codigo")]
    public string Codigo { get; init; } = "ERROR_INTERNO";

    /// <summary>Codigo HTTP devuelto al cliente.</summary>
    [JsonPropertyName("status")]
    public int Status { get; init; }

    /// <summary>Mensaje comprensible para la persona que consume el API.</summary>
    [JsonPropertyName("mensaje")]
    public string Mensaje { get; init; } = "";

    /// <summary>Marca de tiempo del error en UTC.</summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// Identificador de correlacion. Es el mismo TraceIdentifier de la peticion
    /// que aparece en la entrada del log, para poder rastrearla de extremo a extremo.
    /// </summary>
    [JsonPropertyName("traceId")]
    public string TraceId { get; init; } = "";

    /// <summary>Detalle por campo cuando el fallo son validaciones de formato.</summary>
    [JsonPropertyName("errores")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string[]>? Errores { get; init; }
}
