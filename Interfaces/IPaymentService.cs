public interface IPaymentService
{
    Task<(bool success, string transactionId)> ProcessPaymentAsync(string userId, decimal amount);
}
