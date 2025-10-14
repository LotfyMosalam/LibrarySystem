using FluentValidation.AspNetCore;
using Library.Api.Middleware;
using Library.Application;
using Library.Application.Interfaces;
using Library.Infrastructure.Identity;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Library.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ---------- Configuration ----------
var configuration = builder.Configuration;
var services = builder.Services;
var env = builder.Environment;

// ---------- Serilog ----------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ---------- Controllers & Validation ----------
services.AddControllers()
    .AddFluentValidation(cfg => cfg.RegisterValidatorsFromAssemblyContaining<Program>());

// ---------- API Behavior Customization ----------
services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value.Errors.Count > 0)
            .Select(e => new { Field = e.Key, Errors = e.Value.Errors.Select(x => x.ErrorMessage) })
            .ToArray();

        return new BadRequestObjectResult(new { message = "Model validation failed", errors });
    };
});

// ---------- CORS ----------
services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// ---------- Swagger ----------
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Library API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

// ---------- Rate Limiting ----------
services.AddRateLimiter(opts =>
{
    opts.AddPolicy("GlobalPolicy", httpContext =>
    {
        var userId = httpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var partitionKey = userId ?? remoteIp;

        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 60,
            Window = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 0
        });
    });
});

// ---------- Database ----------
services.AddDbContext<LibraryDbContext>(options =>
{
    var cs = configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(cs, sql => sql.MigrationsAssembly("Library.Infrastructure"));
});

// ---------- Identity ----------
services.AddIdentityCore<LibraryUser>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<LibraryRole>()
.AddEntityFrameworkStores<LibraryDbContext>();

services.AddIdentityServices(configuration);

// ---------- Authentication: JWT ----------
var jwtSection = configuration.GetSection("Jwt");
var issuer = jwtSection["Issuer"];
var audience = jwtSection["Audience"];
var secret = jwtSection["Secret"] ?? throw new Exception("Jwt:Secret must be set in appsettings.json");

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        IssuerSigningKey = key,
        ValidateIssuerSigningKey = true
    };
});

// ---------- Authorization Policies ----------
services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdministrator", policy => policy.RequireRole("Administrator"));
    options.AddPolicy("RequireLibrarianOrAdmin", policy => policy.RequireRole("Librarian", "Administrator"));
});

// ---------- Dependency Injection ----------
services.AddApplicationServices();
services.AddInfrastructureServices(configuration);
services.AddScoped<IActivityLogger, ActivityLogger>();

// ---------- Build App ----------
var app = builder.Build();

// ---------- Development Seeder ----------
if (app.Environment.IsDevelopment())
{
    var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@library.local";
    var adminPassword = configuration["Seed:AdminPassword"] ?? "Admin@123";

    await IdentitySeeder.SeedAsync(app.Services, adminEmail, adminPassword);

    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error");
}

// ---------- Middlewares ----------
app.UseSerilogRequestLogging();
app.UseCors("AllowAll"); 
app.UseRateLimiter();
app.UseGlobalExceptionMiddleware();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseSerilogEnrich();
app.UseAuthorization();
app.MapControllers();

app.Run();
