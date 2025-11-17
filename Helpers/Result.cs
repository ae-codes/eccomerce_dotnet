namespace ecommerce_dotnet_api.Helpers
{
    public class Result
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }

        public static Result Ok(object? data = null) => new() { Success = true, Data = data };
        public static Result Fail(string message) => new() { Success = false, Message = message };
    }
}
