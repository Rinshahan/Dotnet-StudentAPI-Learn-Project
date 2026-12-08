using System.Text.Json.Serialization;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }
    public static ApiResponse<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Fail(string message = "Failed") => new()
    {
        Success = false,
        Message = message,
    };

    public static ApiResponse<T> SuccessMessage(string message = "Failed") => new()
    {
        Success = false,
        Message = message,
    };
}