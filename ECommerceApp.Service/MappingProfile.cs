using AutoMapper;
using ECommerceApp.Data.Entities;
using ECommerceApp.Service.DTOs;

namespace ECommerceApp.Service;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<CreateUserDto, UserDto>();

        CreateMap<Product, ProductDto>();
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username));
        
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
    }
}
