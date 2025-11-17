using ecommerce_dotnet_api.Interfaces;
using ecommerce_dotnet_api.Models;
using System.Linq;
using ecommerce_dotnet_api.Repository;

namespace ecommerce_dotnet_api.Service
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo) { _cartRepo = cartRepo; _productRepo = productRepo; }

        public async Task<Cart> GetOrCreateCartAsync(string userId)
        {
            var carts = await _cartRepo.GetAllAsync();
            var cart = carts.FirstOrDefault(c => c.UserId == userId);
            if (cart != null) return cart;
            cart = new Cart { UserId = userId, Items = new List<CartItem>() };
            await _cartRepo.AddAsync(cart); await _cartRepo.SaveChangesAsync(); return cart;
        }

        public async Task AddToCartAsync(string userId, int productId, int qty)
        {
            var product = await _productRepo.GetByIdAsync(productId) ?? throw new KeyNotFoundException("Product not found");
            if (product.Stock < qty) throw new InvalidOperationException("Not enough stock");

            var cart = await GetOrCreateCartAsync(userId);
            var existing = cart.Items?.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null) { existing.Quantity += qty; _cartRepo.Update(existing); }
            else { var ci = new CartItem { CartId = cart.Id, ProductId = productId, Quantity = qty }; await _cartRepo.AddAsync(ci); }
            await _cartRepo.SaveChangesAsync();
        }

        public async Task RemoveFromCartAsync(string userId, int cartItemId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            var item = cart.Items?.FirstOrDefault(i => i.Id == cartItemId) ?? throw new KeyNotFoundException("Cart item not found");
            // Fix: Use the correct repository for CartItem
            if (_cartRepo is IGenericRepository<CartItem> cartItemRepo)
            {
                cartItemRepo.Remove(item);
                await cartItemRepo.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException("Cart repository does not support removing CartItem.");
            }
        }
    }
}
