using Crud.Application;
using Crud.Domain;
using Microsoft.EntityFrameworkCore;
using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Crud.Infrastructure;

public sealed class CrudStore(CrudDbContext db) : ICrudStore
{
    public IQueryable<House> Houses => db.Houses;
    public IQueryable<HousePart> Parts => db.HouseParts;
    public IQueryable<User> Users => db.Users;
    public Task<List<T>> ListAsync<T>(IQueryable<T> query, CancellationToken ct) => query.ToListAsync(ct);
    public Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken ct) => query.CountAsync(ct);
    public void Add(House house) => db.Houses.Add(house);
    public void Add(HousePart part) => db.HouseParts.Add(part);
    public void Remove(House house) => db.Houses.Remove(house);
    public void Remove(HousePart part) => db.HouseParts.Remove(part);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
public sealed class ProcedureAudit(ILogger<ProcedureAudit> logger) : BackgroundService, IProcedureAudit
{
    readonly Channel<(string Operation, Guid Id)> queue = Channel.CreateUnbounded<(string, Guid)>(
        new UnboundedChannelOptions { SingleReader = true });
    public void Record(string operation, Guid entityId) => queue.Writer.TryWrite((operation, entityId));
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var item in queue.Reader.ReadAllAsync(stoppingToken))
                logger.LogInformation("Procedimiento {Operation} entidad {EntityId} fecha {Timestamp}", item.Operation, item.Id, DateTimeOffset.UtcNow);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
    }
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        queue.Writer.TryComplete();
        await base.StopAsync(cancellationToken);
    }
}
