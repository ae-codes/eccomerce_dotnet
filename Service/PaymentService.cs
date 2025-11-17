namespace ecommerce_dotnet_api.Service
{
    public class PaymentService : IPaymentService
    {
        public Task<(bool success, string transactionId)> ProcessPaymentAsync(string userId, decimal amount)
        {
            // mock
            return Task.FromResult((true, $"MOCK-{Guid.NewGuid():N}"));
        }
    }
}
