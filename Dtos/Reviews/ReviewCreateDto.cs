namespace ecommerce_dotnet_api.Dtos.Reviews
{
    public class ReviewCreateDto
    {
        public int ProductId { get; set; }
        public int Rating { get; set; }  // 1..5
        public string? Comment { get; set; }
    }
}
