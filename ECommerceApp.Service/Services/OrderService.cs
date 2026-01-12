using AutoMapper;
using ECommerceApp.Data;
using ECommerceApp.Data.Entities;
using ECommerceApp.Service.DTOs;
using ECommerceApp.Service.Interfaces;
using ECommerceApp.Service.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceApp.Service.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public OrderService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResponse<OrderDto>> CreateOrderAsync(CreateOrderDto dto)
    {
        var user = await _context.Users.FindAsync(dto.UserId);
        if (user == null) return ApiResponse<OrderDto>.Fail("User not found");

        var order = new Order
        {
            UserId = dto.UserId,
            OrderCode = System.Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
        };

        decimal total = 0;
        foreach (var itemDto in dto.Items)
        {
            var product = await _context.Products.FindAsync(itemDto.ProductId);
            if (product == null) continue;

            if (product.Stock < itemDto.Quantity)
                return ApiResponse<OrderDto>.Fail($"Insufficient stock for {product.Name}");

            product.Stock -= itemDto.Quantity;
            
            var orderItem = new OrderItem
            {
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                UnitPrice = product.Price
            };
            order.OrderItems.Add(orderItem);
            total += orderItem.UnitPrice * orderItem.Quantity;
        }

        if (order.OrderItems.Count == 0)
            return ApiResponse<OrderDto>.Fail("No valid items in order");

        order.TotalPrice = total;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        
        var orderDto = _mapper.Map<OrderDto>(order);
        orderDto.Username = user.Username; 
 
        
        return ApiResponse<OrderDto>.Ok(orderDto, "Order created");
    }

    public async Task<ApiResponse<List<OrderDto>>> GetOrdersByUserIdAsync(int userId)
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Include(o => o.User)
            .Where(o => o.UserId == userId)
            .ToListAsync();

        return ApiResponse<List<OrderDto>>.Ok(_mapper.Map<List<OrderDto>>(orders));
    }
}
