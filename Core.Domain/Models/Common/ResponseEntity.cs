namespace Core.Domain.Models.Common
{
    public class ResponseEntity<T>
    {
        public T? Result { get; set; }
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
