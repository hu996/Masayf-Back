namespace Masayef.Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();
    public int StatusCode { get; set; } = 200;

    public static ApiResponse<T> Ok(T data, string message = "تمت العملية بنجاح", int statusCode = 200)
    {
        return new() { Success = true, Data = data, Message = message, StatusCode = statusCode };
    }

    public static ApiResponse<T> Fail(string message, List<string>? errors = null, int statusCode = 400)
    {
        return new() { Success = false, Message = message, Errors = errors ?? new(), StatusCode = statusCode };
    }
}
