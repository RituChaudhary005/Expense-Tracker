
using System.Text;
using ExpenseTracker.Api;
using ExpenseTracker.Core;
using ExpenseTracker.Core.Services;
using ExpenseTracker.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// JWT configuration
var jwtKey = config["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Set Jwt:Key (32+ characters).");

// Database connection string
var connectionString = config.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection is missing from appsettings.json");

// Dependency Injection

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();

builder.Services.AddSingleton<ISecurityService>(
    new SecurityService(jwtKey));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ExpenseService>();

// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token here."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// CORS configuration
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(
            config.GetSection("Cors:Origins").Get<string[]>() ?? [])
        .AllowAnyHeader()
        .AllowAnyMethod()));

// JWT Authentication
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey))
            };
    });

builder.Services.AddAuthorization();

// Build application
var app = builder.Build();

// Create database on first run
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

    if (app.Environment.IsDevelopment() &&
        config.GetValue<bool>("SeedDemoData"))
    {
        await DemoData.AddAsync(scope.ServiceProvider);
    }
}

// HTTP Request Pipeline

app.UseCors();

// Exception handling
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (NotFoundException e)
    {
        await Fail(context, 404, e.Message);
    }
    catch (ConflictException e)
    {
        await Fail(context, 409, e.Message);
    }
    catch (InvalidLoginException e)
    {
        await Fail(context, 401, e.Message);
    }
});

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Helper method
static Task Fail(
    HttpContext context,
    int status,
    string message)
{
    context.Response.StatusCode = status;

    return context.Response.WriteAsJsonAsync(
        new { detail = message });
}
