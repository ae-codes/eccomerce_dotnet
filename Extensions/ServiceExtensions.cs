//using AutoMapper;
//using ecommerce_dotnet_api.Data;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Cors.Infrastructure;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;

//using ecommerce_dotnet_api.Mappers;
//using ecommerce_dotnet_api.Repository;

//using ecommerce_dotnet_api.Service;
//using ecommerce_dotnet_api.Interfaces;

//namespace ecommerce_dotnet_api.Extensions
//{
//    public static class ServiceExtensions
//    {
//        public static IServiceCollection AddProjectServices(this IServiceCollection services, IConfiguration config)
//        {
//            services.AddDbContext<AppDbContext>(opt =>
//                opt.UseSqlServer(config.GetConnectionString("DefaultConnection")));

//            services.AddIdentity<IdentityUser, IdentityRole>(opt => { opt.Password.RequireNonAlphanumeric = false; })
//                .AddEntityFrameworkStores<AppDbContext>()
//                .AddDefaultTokenProviders();

//            var jwt = config.GetSection("JwtSettings");
//            var key = Encoding.UTF8.GetBytes(jwt["Key"]);
//            services.AddAuthentication(options =>
//            {
//                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//            }).AddJwtBearer(opts =>
//            {
//                opts.TokenValidationParameters = new TokenValidationParameters
//                {
//                    ValidateIssuer = true,
//                    ValidIssuer = jwt["Issuer"],
//                    ValidateAudience = true,
//                    ValidAudience = jwt["Audience"],
//                    ValidateIssuerSigningKey = true,
//                    IssuerSigningKey = new SymmetricSecurityKey(key),
//                    ValidateLifetime = true
//                };
//            });

//            services.AddAutoMapper(typeof(MappingProfile));

//            // Repositories
//            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
//            services.AddScoped<IProductRepository, ProductRepository>();
//            services.AddScoped<ICategoryRepository, CategoryRepository>();
//            services.AddScoped<IOrderRepository, OrderRepository>();
//            services.AddScoped<ICartRepository, CartRepository>();
//            services.AddScoped<IReviewRepository, ReviewRepository>();

//            // Services
//            services.AddScoped<IProductService, ProductService>();
//            services.AddScoped<ICategoryService, CategoryService>();
//            services.AddScoped<IOrderService, OrderService>();
//            services.AddScoped<ICartService, CartService>();
//            services.AddScoped<IAuthService, AuthService>();
//            services.AddScoped<IReviewService, ReviewService>();
//            services.AddScoped<IPaymentService, PaymentService>();

//            return services;
//        }
//    }
//}



using ecommerce_dotnet_api.Interfaces;
using ecommerce_dotnet_api.Repository;
using ecommerce_dotnet_api.Service;
using Microsoft.Extensions.DependencyInjection;

namespace ecommerce_dotnet_api.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection RegisterRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        return services;
    }

    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        //services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }
}
