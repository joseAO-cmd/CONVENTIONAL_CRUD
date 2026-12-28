using Crud.Application;
using Crud.Domain;

var store = new MemoryStore();
var audit = new Audit();
var service = new HousingService(store, audit);
var ct = CancellationToken.None;
var user = new User { Name = "Ana" };
store.UserList.Add(user);
void Check(bool condition, string label)
{
    if (!condition) throw new Exception(label);
    Console.WriteLine("OK " + label);
}
async Task Invalid(Func<Task> action, string label)
{
    try { await action(); } catch (InputException) { Check(true, label); return; }
    throw new Exception(label);
}
await Invalid(() => service.SaveHouse(null, new("", "Calle", user.Id), ct), "Nombre obligatorio");
var house = await service.SaveHouse(null, new("Casa", "Calle", user.Id), ct);
Check((await service.ListHouses(1, 10, ct)).Total == 1, "Listado de casas");
await Invalid(() => service.ListHouses(0, 10, ct), "Paginación inválida");
await Invalid(() => service.SavePart(null, new(house.Id, "Sala", "Centro", -1), ct), "Tamaño inválido");
var part = await service.SavePart(null, new(house.Id, "Sala", "Centro", 12.5m), ct);
Check((await service.ListParts(house.Id, ct)).Count == 1, "Partes de casa");
Check((await service.GetPart(part.Id, ct)).Size == 12.5m, "Detalle");
await service.SavePart(part.Id, new(house.Id, "Sala grande", "Centro", 14), ct);
var report = await service.Report(user.Id, house.Id, part.Id, ct);
Check(report.HouseCount == 1 && report.PartCount == 1 && report.TotalArea == 14, "Reporte filtrado");
Check((await service.Report(Guid.NewGuid(), null, null, ct)).HouseCount == 0, "Filtro sin resultados");
await service.DeletePart(part.Id, ct);
await service.DeleteHouse(house.Id, ct);
Check((await service.ListHouses(1, 10, ct)).Total == 0 && audit.Count == 5, "Eliminación y auditoría");

sealed class Audit : IProcedureAudit
{
    public int Count { get; private set; }
    public void Record(string operation, Guid entityId) => Count++;
}
sealed class MemoryStore : ICrudStore
{
    public List<User> UserList { get; } = [];
    readonly List<House> houses = [];
    readonly List<HousePart> parts = [];
    public IQueryable<House> Houses => houses.AsQueryable();
    public IQueryable<HousePart> Parts => parts.AsQueryable();
    public IQueryable<User> Users => UserList.AsQueryable();
    public Task<List<T>> ListAsync<T>(IQueryable<T> query, CancellationToken ct) => Task.FromResult(query.ToList());
    public Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken ct) => Task.FromResult(query.Count());
    public void Add(House house) => houses.Add(house);
    public void Add(HousePart part) => parts.Add(part);
    public void Remove(House house) => houses.Remove(house);
    public void Remove(HousePart part) => parts.Remove(part);
    public Task SaveAsync(CancellationToken ct)
    {
        foreach (var h in houses)
        {
            h.User = UserList.Single(u => u.Id == h.UserId);
            h.Parts = parts.Where(p => p.HouseId == h.Id).ToList();
        }
        foreach (var p in parts) p.House = houses.Single(h => h.Id == p.HouseId);
        return Task.CompletedTask;
    }
}
