using ecommerce_dotnet_api.Interfaces;
using ecommerce_dotnet_api.Models;
using System.Linq;
using ecommerce_dotnet_api.Repository;

namespace ecommerce_dotnet_api.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;
        public OrderService(IOrderRepository orderRepo, ICartRepository cartRepo, IProductRepository productRepo) { _orderRepo = orderRepo; _cartRepo = cartRepo; _productRepo = productRepo; }

        public async Task<Order> CreateOrderAsync(string userId)
        {
            var cart = (await _cartRepo.GetAllAsync()).FirstOrDefault(c => c.UserId == userId);
            if (cart == null || cart.Items == null || !cart.Items.Any()) throw new InvalidOperationException("Cart empty");

            var order = new Order { UserId = userId, Items = new List<OrderItem>() };
            decimal total = 0m;

            foreach (var item in cart.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId) ?? throw new KeyNotFoundException("Product not found");
                if (product.Stock < item.Quantity) throw new InvalidOperationException($"Not enough stock for {product.Name}");
                product.Stock -= item.Quantity;
                _productRepo.Update(product);

                var oi = new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity, UnitPrice = product.Price };
                order.Items.Add(oi);
                total += product.Price * item.Quantity;
            }

            order.Total = total;
            await _orderRepo.AddAsync(order);
            await _productRepo.SaveChangesAsync();
            await _orderRepo.SaveChangesAsync();

            foreach (var ci in cart.Items.ToList()) _cartRepo.Remove(ci);
            await _cartRepo.SaveChangesAsync();

            return order;
        }

        public async Task<IEnumerable<Order>> GetByUserAsync(string userId) => (await _orderRepo.GetAllAsync()).Where(o => o.UserId == userId);
        public async Task<Order?> GetByIdAsync(int id) => await _orderRepo.GetByIdAsync(id);
    }
}
