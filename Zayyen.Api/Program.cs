using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Zayyen.Api.Middlewares;
using Zayyen.Application;
using Zayyen.Application.Behaviors;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Helping;
using Zayyen.Database;
using Zayyen.Extensions;
using Zayyen.Hubs;
using Zayyen.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenJwtAuth();

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "https://fashion-one-xi.vercel.app",
                "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));


});

// MediatR + FluentValidation + Pipeline Behavior (تسجيل موحد)
var applicationAssembly = typeof(IAssemblyMarker).Assembly;

builder.Services.AddValidatorsFromAssembly(applicationAssembly);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(applicationAssembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Identity
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Configuration
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JWT"));

// HttpContext
builder.Services.AddHttpContextAccessor();

builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

builder.Services.AddScoped<IUrlHelper>(factory =>
{
    var actionContext = factory
        .GetRequiredService<IActionContextAccessor>()
        .ActionContext;

    return new UrlHelper(actionContext!);
});

// Application Services
builder.Services.AddApplicationServices();

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());

        options.JsonSerializerOptions.Converters.Add(
            new TimeOnlyJsonConverter());
    });

// JWT Authentication
builder.Services.AddCustomJwtAuth(builder.Configuration);

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();


// Serilog
app.UseSerilogRequestLogging();

app.UseMiddleware<GlobalExceptionMiddleware>();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Application started successfully");

// Static Files
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

// CORS
app.UseCors("AllowFrontend");

// Identity Seeder
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<User>>();
    var dbContext = services.GetRequiredService<ApplicationDbContext>();

    await IdentitySeeder.SeedDataAsync(
        roleManager,
        userManager,
        dbContext,
        builder.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

// Swagger
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "Zayyen API V1");

    options.EnableTryItOutByDefault();
});

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Endpoints
app.MapControllers();
app.MapHub<ChatHub>("/chatHub");
app.MapGet("/debug-image", () =>
{
    var path = Path.Combine(app.Environment.ContentRootPath,
        "wwwroot", "uploads", "6f8619c9-a78b-4e0a-8c6f-b2db4ab66715.png");

    return Results.Ok(new
    {
        contentRoot = app.Environment.ContentRootPath,
        webRoot = app.Environment.WebRootPath,
        path,
        exists = File.Exists(path)
    });
});

app.Run();