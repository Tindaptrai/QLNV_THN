using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using API_QUANLYNHANVIEN.Repositories;
using API_QUANLYNHANVIEN.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
// Alias BCrypt
using BCryptNet = BCrypt.Net.BCrypt;

var builder = WebApplication.CreateBuilder(args);

// ===== DbContext =====
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Repositories & Services =====
builder.Services.AddScoped<INhanVienRepository, NhanVienRepository>();
builder.Services.AddScoped<IBangLuongRepository, BangLuongRepository>();
builder.Services.AddScoped<PayrollService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<EmailService>();

// ===== CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ===== Controllers + Swagger =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API_QUANLYNHANVIEN",
        Version = "v1"
    });

    // Định nghĩa Bearer cho nút Authorize
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập token theo dạng: Bearer {token}"
    });

    // Áp dụng Bearer cho mọi endpoint có [Authorize]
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
            Array.Empty<string>()
        }
    });
});

// ===== JWT Authentication =====
var jwtSettings = builder.Configuration.GetSection("JWTKey");
var secretKey = jwtSettings["Secret"]
                ?? throw new InvalidOperationException("JWTKey:Secret is missing.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["ValidIssuer"],

        ValidateAudience = true,
        ValidAudience = jwtSettings["ValidAudience"],

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

// ===== SEED ADMIN MẶC ĐỊNH (MẬT KHẨU ĐÃ MÃ HÓA) =====
using (var scope = app.Services.CreateScope())
{
    var scopedServices = scope.ServiceProvider;
    var context = scopedServices.GetRequiredService<ApplicationDbContext>();

    context.Database.EnsureCreated();

    // Seed VaiTro nếu chưa có
    if (!context.VaiTros.Any())
    {
        context.VaiTros.AddRange(
            new VaiTro { TenVaiTro = "Admin" },        // ID ~ 1
            new VaiTro { TenVaiTro = "HR/Manager" },   // ID ~ 2
            new VaiTro { TenVaiTro = "Nhân viên" }     // ID ~ 3
        );
        context.SaveChanges();
    }


    // Lấy vai trò Admin
    var adminRole = context.VaiTros.FirstOrDefault(v => v.TenVaiTro == "Admin");

    // Seed 1 tài khoản admin nếu chưa có
    if (adminRole != null && !context.Admins.Any())
    {
        var admin = new Admin
        {
            TenDangNhap = "admin",
            Email = "admin@example.com",
            PasswordHash = BCryptNet.HashPassword("Admin@123"),
            IsActive = true,
            MaVaiTro = adminRole.MaVaiTro
        };

        context.Admins.Add(admin);
        context.SaveChanges();
    }
}


// ===== Middleware pipeline =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
