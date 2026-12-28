using Crud.Infrastructure;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Configure ConnectionStrings__Database.");
builder.Services.AddDbContext<CrudDbContext>(options => options.UseNpgsql(connection));
var app = builder.Build();
app.MapGet("/api/status", () => Results.Ok(new { application = "CRUD_CONVENCIONAL", status = "ready" }));
if (args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<CrudDbContext>().Database.MigrateAsync();
    return;
}
app.Run();