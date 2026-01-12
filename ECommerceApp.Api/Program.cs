using ECommerceApp.Api.Infrastructure;
using ECommerceApp.Data;
using ECommerceApp.Service;
using ECommerceApp.Service.DTOs;
using ECommerceApp.Service.Interfaces;
using ECommerceApp.Service.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ECommerceApp API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddSingleton<AutoMapper.IMapper>(sp =>
{
    var config = new AutoMapper.MapperConfiguration(cfg =>
    {
        cfg.AddProfile(new MappingProfile());
    });
    return config.CreateMapper();
});
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


var userGroup = app.MapGroup("/api/v1/minimal/users").WithTags("MinimalUsers").WithOpenApi();

userGroup.MapGet("/", async (IUserService userService) => await userService.GetAllAsync());
userGroup.MapGet("/{id}", async (int id, IUserService userService) => await userService.GetByIdAsync(id));
userGroup.MapPost("/", async (CreateUserDto dto, IUserService userService) => await userService.RegisterAsync(dto));
userGroup.MapPut("/{id}", async (int id, CreateUserDto dto, IUserService userService) => await userService.UpdateAsync(id, dto));
userGroup.MapDelete("/{id}", async (int id, IUserService userService) => await userService.DeleteAsync(id));

app.Run();
