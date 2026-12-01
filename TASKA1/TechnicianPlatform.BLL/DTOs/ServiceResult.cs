namespace TechnicianPlatform.BLL.DTOs
{
    public class ServiceResult
    {
        public bool Succeeded { get; set; }
        public string? ErrorMessage { get; set; }

        public static ServiceResult Success() => new() { Succeeded = true };
        public static ServiceResult Failure(string message) => new() { Succeeded = false, ErrorMessage = message };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; set; }

        public static ServiceResult<T> Success(T data) => new() { Succeeded = true, Data = data };
        public static new ServiceResult<T> Failure(string message) => new() { Succeeded = false, ErrorMessage = message };
    }
}
