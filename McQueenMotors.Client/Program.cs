using McQueenMotors.Client.State;
using McQueenMotors.Client;
using McQueenMotors.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException(
        "ApiBaseUrl mangler i konfigurationen.");

// Tilføj CarFilterState som en scoped service, så den kan deles mellem komponenter.
builder.Services.AddScoped<CarFilterState>();

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuthorizationMessageHandler>();

builder.Services.AddHttpClient(
    "McQueenMotorsApi",
    client =>
    {
        client.BaseAddress = new Uri(
            new Uri(builder.HostEnvironment.BaseAddress),
            apiBaseUrl);
    })
    .AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>()
        .CreateClient("McQueenMotorsApi"));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<CarService>();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<SaleService>();
builder.Services.AddScoped<ReportService>();

// McQueen AI
builder.Services.AddScoped<AiChatService>();

builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<JwtAuthenticationStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(
    provider => provider.GetRequiredService<JwtAuthenticationStateProvider>());

await builder.Build().RunAsync();
