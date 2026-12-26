using System.Text;
using CleanHouse.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Buổi 3: EF Core Code-First. Mặc định SQL Server (CleanHouseDb),
// đổi "DatabaseProvider": "MySql" trong appsettings.json để dùng MySQL
// với ConnectionStrings:MySqlConnection.
var databaseProvider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<CleanHouseDbContext>(options =>
{
    if (string.Equals(databaseProvider, "MySql", StringComparison.OrdinalIgnoreCase))
    {
        var mySqlConnectionString =
            builder.Configuration.GetConnectionString("MySqlConnection");
        options.UseMySql(mySqlConnectionString,
            ServerVersion.AutoDetect(mySqlConnectionString));
    }
    else
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"));
    }
});

// JWT Bearer cho phân quyền Admin / Cashier / Warehouse (Buổi 4)
var jwtSecret = builder.Configuration["JwtSettings:Secret"]
    ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "CleanHouse API", Version = "v1" });
    // Nút Authorize trên Swagger UI: dán JWT lấy từ POST /api/auth/login
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT token (không cần gõ chữ Bearer)."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// Thứ tự bắt buộc: Authentication trước Authorization,
// ngược lại mọi request có token vẫn bị 401.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Buổi 5 - Tiết 3: tạo sẵn Stored Procedure báo cáo nếu DB đã tồn tại.
// Nếu chưa chạy Update-Database thì bỏ qua, không làm sập API;
// script tương đương để chạy tay trong SSMS ở Database/StoredProcedures.sql.
if (string.Equals(databaseProvider, "MySql", StringComparison.OrdinalIgnoreCase))
{
    // MySQL: tạo schema + seed trực tiếp, không dùng migration SQL Server.
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CleanHouseDbContext>();
        db.Database.EnsureCreated();
        var mySqlConnection = builder.Configuration.GetConnectionString("MySqlConnection");
        if (!string.IsNullOrWhiteSpace(mySqlConnection))
            MySqlStoredProcedureInitializer.EnsureCreated(mySqlConnection);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex,
            "Chưa tạo được database MySQL. Kiểm tra MySQL đang chạy và " +
            "ConnectionStrings:MySqlConnection trong appsettings.json.");
    }
}
else if (!string.IsNullOrWhiteSpace(connectionString))
{
    try
    {
        StoredProcedureInitializer.EnsureCreated(connectionString);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex,
            "Chưa tạo được Stored Procedure báo cáo. Hãy chạy Update-Database rồi khởi động lại API, " +
            "hoặc chạy Database/StoredProcedures.sql trong SSMS trên CleanHouseDb.");
    }
}

app.Run();
