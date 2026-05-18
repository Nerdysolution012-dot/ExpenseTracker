namespace ExpenseTracker.API.DTO
{
    public class APIResponse<TData>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public TData? Data { get; set; }
        public object? Errors { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;


        public static APIResponse<TData> Create(bool success, int statusCode, string message, TData? data = default, object? errors = null)
        {
            return new APIResponse<TData>
            {
                Success = success,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Errors = errors
            };
        }

        public static APIResponse<TData> Ok(TData? data, string message) => Create(true, 200, message, data);
        public static APIResponse<TData> CreateAt(TData? data, string message) => Create(true, 201, message, data);
        public static APIResponse<TData> BadRequest(string message, object? errors = null) => Create(false, 400, message, errors: errors);
        public static APIResponse<TData> NotFound(string message = "Resources cant be find") => Create(false, 404, message);
    }
}
