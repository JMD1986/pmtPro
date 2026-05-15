using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Practice.Api;
using Practice.Api.Data;
using Practice.Api.Options;
using Practice.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.Configure<PaymentLimitsOptions>(
    builder.Configuration.GetSection(PaymentLimitsOptions.SectionName));

var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=practice.db";
var isTesting = builder.Environment.EnvironmentName == "Testing";

builder.Services.AddSingleton<DemoSaveChangesInterceptor>();

void ConfigurePracticeDbContext(IServiceProvider serviceProvider, DbContextOptionsBuilder options)
{
    if (isTesting)
        options.UseInMemoryDatabase("PracticeTests");
    else
        options.UseSqlite(connectionString);

    options.AddInterceptors(serviceProvider.GetRequiredService<DemoSaveChangesInterceptor>());
}

builder.Services.AddDbContext<PracticeDbContext>(ConfigurePracticeDbContext);
builder.Services.AddDbContextFactory<PracticeDbContext>(ConfigurePracticeDbContext);

builder.Services.AddScoped<IPolicyholderService, PolicyholderService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IAppStatisticsService, AppStatisticsService>();

builder.Services.AddCors(o =>
{
    o.AddPolicy(
        "DevCors",
        p => p.WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("DevCors");
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PracticeDbContext>();
    var providerName = db.Database.ProviderName ?? string.Empty;
    if (providerName.Contains("Sqlite", StringComparison.Ordinal))
        await db.Database.MigrateAsync();
    else
        await db.Database.EnsureCreatedAsync();

    await DbSeeder.SeedAsync(db);
}

app.Run();

public partial class Program { }
