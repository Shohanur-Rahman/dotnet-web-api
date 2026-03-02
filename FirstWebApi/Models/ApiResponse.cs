namespace FirstWebApi.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }

        public ApiResponse(bool success, T? data = default, string? message = null)
        {
            Success = success;
            Data = data;
            Message = message;
        }

        ApiResponse(bool success, string? message = null)
        {
            Success = success;
            Message = message;
            Data = default;
        }

        ApiResponse(string? message = null)
        {
            Success = false;
            Message = message;
            Data = default;
        }

        public static ApiResponse<T> SuccessResponse(T data, string? message = null)
        {
            return new ApiResponse<T>(true, data, message);
        }

        public static ApiResponse<T> FailureResponse(string? message = null)
        {
            return new ApiResponse<T>(false, message);
        }
    }
}
