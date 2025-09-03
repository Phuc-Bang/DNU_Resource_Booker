using DNUResourceBooker.API.Data;
using DNUResourceBooker.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Cau hinh CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Cau hinh Entity Framework Core
builder.Services.AddDbContext<DNUContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng ký các service vào DI container
builder.Services.AddScoped<ITaiNguyenService, TaiNguyenService>();
builder.Services.AddScoped<INguoiDungService, NguoiDungService>();
builder.Services.AddScoped<ISystemSettingsService, SystemSettingsService>();
builder.Services.AddScoped<IDatChoService, DatChoService>();

// Log để debug
Console.WriteLine("Đã đăng ký các service:");
Console.WriteLine("- ITaiNguyenService -> TaiNguyenService");
Console.WriteLine("- INguoiDungService -> NguoiDungService");
Console.WriteLine("- ISystemSettingsService -> SystemSettingsService");
Console.WriteLine("- IDatChoService -> DatChoService");

// Cau hinh JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "DefaultSecretKeyForDevelopment";
var key = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// Cau hinh Authorization
builder.Services.AddAuthorization();

// Dang ky cac Service
builder.Services.AddScoped<ILichTaiNguyenService, LichTaiNguyenService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Cau hinh Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "DNU Resource Booker API", 
        Version = "v1",
        Description = "API cho he thong dat phong/thiet bi DNU"
    });

    // Cau hinh JWT cho Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DNU Resource Booker API V1");
        c.RoutePrefix = string.Empty; // Hien thi Swagger UI o trang chu
    });
}

app.UseHttpsRedirection();

// Su dung CORS
app.UseCors("AllowAll");

// Su dung Authentication va Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Seed du lieu khi khoi dong ung dung
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DNUContext>();
    try
    {
        // Tao database neu chua ton tai
        context.Database.EnsureCreated();
        
        // Seed du lieu
        SeedData.Initialize(context);
        Console.WriteLine("Seed du lieu thanh cong!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Loi khi seed du lieu: {ex.Message}");
    }
}

app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.Run();

public partial class Program { }

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
