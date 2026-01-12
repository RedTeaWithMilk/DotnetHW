using ECommerceApp.Service.DTOs;
using ECommerceApp.Service.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceApp.Service.Interfaces;

public interface IUserService
{
    Task<ApiResponse<UserDto>> AuthenticateAsync(LoginDto loginDto);
    Task<ApiResponse<UserDto>> RegisterAsync(CreateUserDto createUserDto);
    Task<ApiResponse<List<UserDto>>> GetAllAsync();
    Task<ApiResponse<UserDto>> GetByIdAsync(int id);
    Task<ApiResponse<UserDto>> UpdateAsync(int id, CreateUserDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}

public interface IProductService
{
    Task<ApiResponse<List<ProductDto>>> GetAllAsync();
    Task<ApiResponse<ProductDto>> GetByIdAsync(int id);
    Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}

public interface IOrderService
{
    Task<ApiResponse<OrderDto>> CreateOrderAsync(CreateOrderDto dto);
    Task<ApiResponse<List<OrderDto>>> GetOrdersByUserIdAsync(int userId);
}
