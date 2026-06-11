using api.makebe.vitrine.infra.crosscutting.Notifications;

namespace api.makebe.vitrine.CrossCutting.Shared.Responses
{
    public sealed class ApiResponse<T>
    {
        public bool Success { get; init; }
        public string? Message { get; init; }
        public T? Data { get; init; }
        public IEnumerable<Notification>? Notifications { get; set; }
        public IEnumerable<T>? Datas { get; set; }
        public bool Retorno { get; set; }

        public static ApiResponse<T> Ok(T data, IEnumerable<Notification>? notifications = null, string message = "Request completed successfully.")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Notifications = notifications
            };
        }

        public static ApiResponse<T> Error(string message, IEnumerable<Notification>? notifications = null, T? data = default)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = data,
                Notifications = notifications
            };
        }
    }
}
