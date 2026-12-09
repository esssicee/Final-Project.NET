using ETFInvestmentSimulator.Config;
using ETFInvestmentSimulator.Data;
using ETFInvestmentSimulator.Services;

var builder = WebApplication.CreateBuilder(args);

// Ensure dbconfig.json is loaded
DatabaseConfig.Reload();

// Add MVC + REST API + Swagger
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ETF Investment Simulator API",
        Version = "v1",
        Description = "REST API for managing ETFs and Investment Portfolios"
    });
});

// Register Repositories
builder.Services.AddScoped<EtfRepository>();
builder.Services.AddScoped<PortfolioRepository>();
builder.Services.AddScoped<SimulationRepository>();
builder.Services.AddScoped<UserRepository>();

// Register Services
builder.Services.AddScoped<EtfService>();
builder.Services.AddScoped<PortfolioService>();
builder.Services.AddScoped<CalculatorService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ETF Investment Simulator API v1");
    c.RoutePrefix = "swagger";
});

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();