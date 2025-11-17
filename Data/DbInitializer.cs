using ecommerce_dotnet_api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ecommerce_dotnet_api.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context, IServiceProvider services)
        {
            await context.Database.MigrateAsync();

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(new Models.Category { Name = "Toys" }, new Models.Category { Name = "Electronics" });
                await context.SaveChangesAsync();
            }

            if (!context.Products.Any())
            {
                var c = context.Categories.First();
                context.Products.AddRange(
                    new Models.Product { Name = "Toy Car", Price = 9.99m, Stock = 100, CategoryId = c.Id },
                    new Models.Product { Name = "Action Figure", Price = 14.99m, Stock = 50, CategoryId = c.Id }
                );
                await context.SaveChangesAsync();
            }

            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            if (await userManager.FindByEmailAsync("admin@local") == null)
            {
                var user = new IdentityUser { UserName = "admin", Email = "admin@local" };
                await userManager.CreateAsync(user, "Admin123$");
            }
        }
    }
}
