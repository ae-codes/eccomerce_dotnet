using AutoMapper;
using ecommerce_dotnet_api.Dtos.Categories;
using ecommerce_dotnet_api.Dtos.Products;
using ecommerce_dotnet_api.Dtos.Reviews;
using ecommerce_dotnet_api.Dtos.Cart;

using ecommerce_dotnet_api.Models;

namespace ecommerce_dotnet_api.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>().ReverseMap();

            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<CategoryCreateDto, Category>();

            CreateMap<Review, ReviewCreateDto>().ReverseMap();
            CreateMap<CartItem, ecommerce_dotnet_api.Dtos.Cart.AddToCartDto>().ReverseMap();
        }
    }
}
