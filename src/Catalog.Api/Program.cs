using Catalog.Application.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<CatalogService>();
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
var app = builder.Build();
app.MapHealthChecks("/health");
app.MapControllers();
app.Run();
