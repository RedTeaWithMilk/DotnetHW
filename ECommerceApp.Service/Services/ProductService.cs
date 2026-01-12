using AutoMapper;
using ECommerceApp.Data;
using ECommerceApp.Data.Entities;
using ECommerceApp.Service.DTOs;
using ECommerceApp.Service.Interfaces;
using ECommerceApp.Service.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceApp.Service.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public ProductService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<ProductDto>>> GetAllAsync()
    {
        var products = await _context.Products.ToListAsync();
        return ApiResponse<List<ProductDto>>.Ok(_mapper.Map<List<ProductDto>>(products));
    }

    public async Task<ApiResponse<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return ApiResponse<ProductDto>.Fail("Product not found");
        return ApiResponse<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
    }

    public async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return ApiResponse<ProductDto>.Ok(_mapper.Map<ProductDto>(product), "Product created");
    }

    public async Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return ApiResponse<ProductDto>.Fail("Product not found");

        _mapper.Map(dto, product);
        product.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        return ApiResponse<ProductDto>.Ok(_mapper.Map<ProductDto>(product), "Product updated");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return ApiResponse<bool>.Fail("Product not found");

        product.IsDeleted = true;
        product.UpdatedAt = DateTime.UtcNow;

        
        await _context.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Product deleted");
    }
}
