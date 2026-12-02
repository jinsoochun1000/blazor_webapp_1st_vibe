namespace Kms.Shared.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public T? Data { get; set; }
    public int TotalCount { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null, int totalCount = 0)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message,
            TotalCount = totalCount > 0 ? totalCount : (data is System.Collections.ICollection c ? c.Count : 1)
        };
    }

    public static ApiResponse<T> Fail(string message)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message
        };
    }
}
