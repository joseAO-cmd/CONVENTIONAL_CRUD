using Crud.Application;
using Crud.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Configure ConnectionStrings__Database.");
builder.Services.AddDbContext<CrudDbContext>(options => options.UseNpgsql(connection));
builder.Services.AddScoped<ICrudStore, CrudStore>();
builder.Services.AddScoped<HousingService>();
builder.Services.AddSingleton<ProcedureAudit>();
builder.Services.AddSingleton<IProcedureAudit>(sp => sp.GetRequiredService<ProcedureAudit>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<ProcedureAudit>());
var app = builder.Build();
app.UseExceptionHandler(handler => handler.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var status = error switch { InputException => 400, MissingException => 404, _ => 500 };
    context.Response.StatusCode = status;
    await context.Response.WriteAsJsonAsync(new { message = status == 500 ? "No se pudo completar la operación." : error?.Message });
}));
app.MapGet("/api/status", () => Results.Ok(new { application = "CRUD_CONVENCIONAL", status = "ready" }));
app.MapGet("/api/houses", (int? page, int? size, HousingService service, CancellationToken ct) =>
    service.ListHouses(page ?? 1, size ?? 20, ct));
app.MapPost("/api/houses", (HouseInput input, HousingService service, CancellationToken ct) =>
    service.SaveHouse(null, input, ct));
app.MapPut("/api/houses/{id:guid}", (Guid id, HouseInput input, HousingService service, CancellationToken ct) =>
    service.SaveHouse(id, input, ct));
app.MapDelete("/api/houses/{id:guid}", async (Guid id, HousingService service, CancellationToken ct) =>
{ await service.DeleteHouse(id, ct); return Results.NoContent(); });
app.MapGet("/api/houses/{id:guid}/parts", (Guid id, HousingService service, CancellationToken ct) => service.ListParts(id, ct));
app.MapGet("/api/parts/{id:guid}", (Guid id, HousingService service, CancellationToken ct) => service.GetPart(id, ct));
app.MapPost("/api/parts", (PartInput input, HousingService service, CancellationToken ct) => service.SavePart(null, input, ct));
app.MapPut("/api/parts/{id:guid}", (Guid id, PartInput input, HousingService service, CancellationToken ct) => service.SavePart(id, input, ct));
app.MapDelete("/api/parts/{id:guid}", async (Guid id, HousingService service, CancellationToken ct) =>
{ await service.DeletePart(id, ct); return Results.NoContent(); });
app.MapGet("/api/report", (Guid? user, Guid? house, Guid? part, HousingService service, CancellationToken ct) =>
    service.Report(user, house, part, ct));
if (args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<CrudDbContext>().Database.MigrateAsync();
    return;
}
app.Run();
