using AutoMapper;
using ECommerceApp.Data;
using ECommerceApp.Data.Entities;
using ECommerceApp.Service.DTOs;
using ECommerceApp.Service.Interfaces;
using ECommerceApp.Service.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceApp.Service.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public UserService(AppDbContext context, IMapper mapper, IConfiguration configuration)
    {
        _context = context;
        _mapper = mapper;
        _configuration = configuration;
    }

    public async Task<ApiResponse<UserDto>> AuthenticateAsync(LoginDto loginDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == loginDto.Username && u.PasswordHash == loginDto.Password);
        if (user == null) return ApiResponse<UserDto>.Fail("Invalid credentials");

        var token = GenerateJwtToken(user);
        
        return ApiResponse<UserDto>.Ok(_mapper.Map<UserDto>(user), token);
    }
    
    private string GenerateJwtToken(User user)
    {
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "SecretKeyMustBeLongerThanThisForHmacSha256");
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            }),
            Expires = DateTime.UtcNow.AddDays(15),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public async Task<ApiResponse<UserDto>> RegisterAsync(CreateUserDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            return ApiResponse<UserDto>.Fail("Username already exists");

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = dto.Password;
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return ApiResponse<UserDto>.Ok(_mapper.Map<UserDto>(user), "User created");
    }

    public async Task<ApiResponse<List<UserDto>>> GetAllAsync()
    {
        var users = await _context.Users.ToListAsync();
        return ApiResponse<List<UserDto>>.Ok(_mapper.Map<List<UserDto>>(users));
    }

    public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return ApiResponse<UserDto>.Fail("User not found");
        return ApiResponse<UserDto>.Ok(_mapper.Map<UserDto>(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateAsync(int id, CreateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return ApiResponse<UserDto>.Fail("User not found");

        user.Username = dto.Username;
        user.Email = dto.Email;
        if (!string.IsNullOrEmpty(dto.Password))
            user.PasswordHash = dto.Password;
        
        user.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        return ApiResponse<UserDto>.Ok(_mapper.Map<UserDto>(user), "User updated");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return ApiResponse<bool>.Fail("User not found");

        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "User deleted");
    }
}
