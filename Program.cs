using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text.Encodings.Web;
using TerminalDirectory.Data;
using TerminalDirectory.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.JsonWriterOptions = new System.Text.Json.JsonWriterOptions
    {
        Indented = false,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    options.UseUtcTimestamp = true;
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

void ConfigureDbContext(DbContextOptionsBuilder options) =>
    options.UseNpgsql(connectionString, npgsql =>
    {
        npgsql.CommandTimeout(300);
        npgsql.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
    });

builder.Services.AddDbContextFactory<DellinDictionaryDbContext>(ConfigureDbContext);
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<DellinDictionaryDbContext>>().CreateDbContext());

builder.Services.AddScoped<ITerminalImportService, TerminalImportService>();
builder.Services.AddScoped<IOfficeQueryService, OfficeQueryService>();
builder.Services.AddHostedService<TerminalImportBackgroundService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Terminal Directory API",
        Version = "v1",
        Description = "API for terminal directory import and search"
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DellinDictionaryDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

await app.RunAsync();
