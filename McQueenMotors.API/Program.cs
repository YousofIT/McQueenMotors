
using System.ClientModel;
using System.Security.Claims;
using System.Text;
using McQueenMotors.API.Services;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Infrastructure.Configuration;
using McQueenMotors.Infrastructure.Data;
using McQueenMotors.Infrastructure.Identity;
using McQueenMotors.Infrastructure.Repositories;
using McQueenMotors.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.IdentityModel.Tokens;
using OpenAI;

 var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Indtast dit JWT-token."
        });

    options.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference =
                        new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type =
                                Microsoft.OpenApi.Models.ReferenceType
                                    .SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });
});

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// ASP.NET Identity
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// JWT
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));

var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JwtSettings mangler i konfigurationen.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings.Key))
            };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userId = context.Principal?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    context.Fail("Ugyldigt bruger-ID.");
                    return;
                }

                var userManager = context.HttpContext
                    .RequestServices
                    .GetRequiredService<UserManager<ApplicationUser>>();

                var user = await userManager.FindByIdAsync(userId);

                if (user is null || !user.IsActive)
                {
                    context.Fail(
                        "Brugeren findes ikke eller er inaktiv.");
                    return;
                }

                var tokenStamp = context.Principal?
                    .FindFirst("security_stamp")?.Value;

                if (string.IsNullOrWhiteSpace(tokenStamp) ||
                    tokenStamp != user.SecurityStamp)
                {
                    context.Fail("Login er ikke længere gyldigt.");
                    return;
                }

                if (user.MustChangePassword)
                {
                    var path = context.HttpContext.Request.Path.Value;

                    var isPasswordChange =
                        string.Equals(
                            path,
                            "/api/password/change",
                            StringComparison.OrdinalIgnoreCase)
                        &&
                        HttpMethods.IsPost(
                            context.HttpContext.Request.Method);

                    if (!isPasswordChange)
                    {
                        context.Fail(
                            "Adgangskoden skal ændres først.");
                        return;
                    }
                }
            }
        };
    });

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientPolicy", policy =>
    {
        policy
            .WithOrigins("https://localhost:7097")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Repositories og services
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICarService, CarService>();

builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();

builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<ISaleService, SaleService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IReportPdfService, ReportPdfService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();

// Login og medarbejdere
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// McQueen AI – Lokal Ollama


builder.Services.AddScoped<McQueenAiTools>();
builder.Services.AddScoped<McQueenAiService>();

builder.Services.AddSingleton<IChatClient>(serviceProvider =>
{
    // Ollama kører på Windows-computeren.
    // Docker bruger host.docker.internal til at nå Windows.
    // Ved lokal kørsel uden Docker bruges localhost.
    var runningInDocker =
        Environment.GetEnvironmentVariable(
            "DOTNET_RUNNING_IN_CONTAINER") == "true";

    var endpoint = runningInDocker
        ? "http://host.docker.internal:11434/v1/"
        : "http://localhost:11434/v1/";

    // Den model, vi allerede har downloadet.
    var model = "qwen3:1.7b";

    // Ollama understøtter OpenAI-kompatible API-kald.
    // "ollama" er kun en pladsholder, ikke en rigtig nøgle.
    var openAiClient = new OpenAIClient(
        new ApiKeyCredential("ollama"),
        new OpenAIClientOptions
        {
            Endpoint = new Uri(endpoint)
        });

    IChatClient ollamaClient = openAiClient
        .GetChatClient(model)
        .AsIChatClient();

    // Microsoft.Extensions.AI udfører funktionskald.
    return new ChatClientBuilder(ollamaClient)
        .UseFunctionInvocation(configure: invocation =>
        {
            invocation.MaximumIterationsPerRequest = 5;
            invocation.MaximumConsecutiveErrorsPerRequest = 1;
            invocation.AllowConcurrentInvocation = false;
            invocation.IncludeDetailedErrors = false;
        })
        .Build();
});

var app = builder.Build();

// Eksisterende seeding af Identity
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        builder.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("ClientPolicy");
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
