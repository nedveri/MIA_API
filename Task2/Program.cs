using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Mapping;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Repositories;
using FoodDeliveryApi.Services;
using FoodDeliveryApi.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

// builder.WebHost.ConfigureKestrel(options =>
// {
//     options.ListenAnyIP(Int32.Parse(port));
// });

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RestaurantDtoValidator>();

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));

builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var connectionString =
        builder.Configuration["MongoDB:ConnectionString"];

    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException(
            "Не налаштовано MongoDB:ConnectionString.");

    return new MongoClient(connectionString);
});

builder.Services.AddScoped(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var databaseName = builder.Configuration["MongoDB:DatabaseName"];

    if (string.IsNullOrWhiteSpace(databaseName))
        throw new InvalidOperationException(
            "Не налаштовано MongoDB:DatabaseName.");

    return client.GetDatabase(databaseName);
});

builder.Services.AddScoped<IRepository<Restaurant>>(sp =>
    new MongoRepository<Restaurant>(
        sp.GetRequiredService<IMongoDatabase>(), "Restaurants"));

builder.Services.AddScoped<IRepository<Dish>>(sp =>
    new MongoRepository<Dish>(
        sp.GetRequiredService<IMongoDatabase>(), "Dishes"));

builder.Services.AddScoped<IRepository<DeliveryOrder>>(sp =>
    new MongoRepository<DeliveryOrder>(
        sp.GetRequiredService<IMongoDatabase>(), "DeliveryOrders"));

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IDeliveryOrderService, DeliveryOrderService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

var jwt = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwt["SecretKey"];

if (string.IsNullOrWhiteSpace(secretKey) ||
    Encoding.UTF8.GetByteCount(secretKey) < 32)
    throw new InvalidOperationException(
        "JwtSettings:SecretKey має містити щонайменше 32 байти.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role,
            NameClaimType = System.Security.Claims.ClaimTypes.Email
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "FoodDeliveryApi",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header
    });

    options.AddSecurityRequirement(new()
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
    app.UseSwagger();
    app.UseSwaggerUI();
// }

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
