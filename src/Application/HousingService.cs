using Crud.Domain;

namespace Crud.Application;

public interface ICrudStore
{
    IQueryable<House> Houses { get; }
    IQueryable<HousePart> Parts { get; }
    IQueryable<User> Users { get; }
    Task<List<T>> ListAsync<T>(IQueryable<T> query, CancellationToken ct);
    Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken ct);
    void Add(House house);
    void Add(HousePart part);
    void Remove(House house);
    void Remove(HousePart part);
    Task SaveAsync(CancellationToken ct);
}
public interface IProcedureAudit
{
    void Record(string operation, Guid entityId);
}
public sealed class InputException(string message) : Exception(message);
public sealed class MissingException(string message) : Exception(message);
public record HouseInput(string Name, string Address, Guid UserId);
public record PartInput(Guid HouseId, string Name, string Location, decimal Size);
public record HouseView(Guid Id, string Name, string Address, Guid UserId, string Owner, int PartCount);
public record PartView(Guid Id, Guid HouseId, string Name, string Location, decimal Size);
public record Page<T>(List<T> Items, int Total, int PageNumber, int PageSize);
public record Choice(Guid Id, string Name);
public record ReportRow(Guid Id, string House, string Address, string Owner, int Parts, decimal Area);
public record ReportData(List<Choice> Users, List<Choice> Houses, List<Choice> Parts,
    List<ReportRow> Rows, int HouseCount, int PartCount, decimal TotalArea,
    List<Metric> HousesByOwner, List<Metric> PartsByHouse, List<Metric> AreaByHouse);
public record Metric(string Label, decimal Value);

public sealed class HousingService(ICrudStore store, IProcedureAudit audit)
{
    static string Text(string? value, int max, string field)
    {
        var result = value?.Trim() ?? "";
        if (result.Length == 0 || result.Length > max)
            throw new InputException($"{field} debe contener entre 1 y {max} caracteres.");
        return result;
    }
    static readonly System.Linq.Expressions.Expression<Func<House, HouseView>> HouseProjection =
        h => new HouseView(h.Id, h.Name, h.Address, h.UserId, h.User.Name, h.Parts.Count);
    static readonly System.Linq.Expressions.Expression<Func<HousePart, PartView>> PartProjection =
        p => new PartView(p.Id, p.HouseId, p.Name, p.Location, p.Size);
    async Task<House> FindHouse(Guid id, CancellationToken ct) =>
        (await store.ListAsync(store.Houses.Where(h => h.Id == id), ct)).FirstOrDefault()
        ?? throw new MissingException("Casa no encontrada.");
    async Task<HousePart> FindPart(Guid id, CancellationToken ct) =>
        (await store.ListAsync(store.Parts.Where(p => p.Id == id), ct)).FirstOrDefault()
        ?? throw new MissingException("Parte no encontrada.");
    public async Task<Page<HouseView>> ListHouses(int page, int size, CancellationToken ct)
    {
        if (page < 1 || size < 1 || size > 100 || page > 1000000)
            throw new InputException("Paginación inválida.");
        var total = await store.CountAsync(store.Houses, ct);
        var items = await store.ListAsync(store.Houses.OrderBy(h => h.Name).ThenBy(h => h.Id)
            .Skip((page - 1) * size).Take(size).Select(HouseProjection), ct);
        return new(items, total, page, size);
    }
    public async Task<HouseView> SaveHouse(Guid? id, HouseInput input, CancellationToken ct)
    {
        var name = Text(input.Name, 160, "Nombre");
        var address = Text(input.Address, 300, "Dirección");
        var owner = (await store.ListAsync(store.Users.Where(u => u.Id == input.UserId), ct)).FirstOrDefault()
            ?? throw new InputException("Seleccione un usuario existente.");
        var house = id.HasValue ? await FindHouse(id.Value, ct) : new House();
        house.Name = name; house.Address = address; house.UserId = owner.Id;
        if (!id.HasValue) store.Add(house);
        await store.SaveAsync(ct);
        audit.Record(id.HasValue ? "Editar casa" : "Registrar casa", house.Id);
        var result = await store.ListAsync(store.Houses.Where(h => h.Id == house.Id).Select(HouseProjection), ct);
        return result.Single();
    }
    public async Task DeleteHouse(Guid id, CancellationToken ct)
    {
        store.Remove(await FindHouse(id, ct));
        await store.SaveAsync(ct); audit.Record("Eliminar casa", id);
    }
    public Task<List<PartView>> ListParts(Guid houseId, CancellationToken ct) =>
        store.ListAsync(store.Parts.Where(p => p.HouseId == houseId).OrderBy(p => p.Name).Select(PartProjection), ct);
    public async Task<PartView> GetPart(Guid id, CancellationToken ct)
    {
        var p = await FindPart(id, ct);
        return new(p.Id, p.HouseId, p.Name, p.Location, p.Size);
    }
    public async Task<PartView> SavePart(Guid? id, PartInput input, CancellationToken ct)
    {
        var name = Text(input.Name, 160, "Nombre");
        var location = Text(input.Location, 300, "Ubicación");
        if (input.Size <= 0 || input.Size > 9999999999.99m || decimal.Round(input.Size, 2) != input.Size)
            throw new InputException("El tamaño debe ser positivo y tener como máximo dos decimales.");
        await FindHouse(input.HouseId, ct);
        var part = id.HasValue ? await FindPart(id.Value, ct) : new HousePart();
        part.HouseId = input.HouseId; part.Name = name; part.Location = location; part.Size = input.Size;
        if (!id.HasValue) store.Add(part);
        await store.SaveAsync(ct); audit.Record(id.HasValue ? "Editar parte" : "Registrar parte", part.Id);
        return new(part.Id, part.HouseId, part.Name, part.Location, part.Size);
    }
    public async Task DeletePart(Guid id, CancellationToken ct)
    {
        store.Remove(await FindPart(id, ct)); await store.SaveAsync(ct); audit.Record("Eliminar parte", id);
    }
    public async Task<ReportData> Report(Guid? user, Guid? house, Guid? part, CancellationToken ct)
    {
        var users = await store.ListAsync(store.Users.OrderBy(u => u.Name).Select(u => new Choice(u.Id, u.Name)), ct);
        var houses = store.Houses.Where(h => !user.HasValue || h.UserId == user);
        var houseChoices = await store.ListAsync(houses.OrderBy(h => h.Name).Select(h => new Choice(h.Id, h.Name)), ct);
        var parts = store.Parts.Where(p => (!user.HasValue || p.House.UserId == user) && (!house.HasValue || p.HouseId == house));
        var partChoices = await store.ListAsync(parts.OrderBy(p => p.Name).Select(p => new Choice(p.Id, p.Name)), ct);
        var selected = houses.Where(h => (!house.HasValue || h.Id == house) &&
            (!part.HasValue || h.Parts.Any(p => p.Id == part)));
        var rows = await store.ListAsync(selected.OrderBy(h => h.Name).Select(h => new ReportRow(
            h.Id, h.Name, h.Address, h.User.Name,
            h.Parts.Count(p => !part.HasValue || p.Id == part),
            h.Parts.Where(p => !part.HasValue || p.Id == part).Sum(p => (decimal?)p.Size) ?? 0)), ct);
        return new(users, houseChoices, partChoices, rows, rows.Count, rows.Sum(r => r.Parts), rows.Sum(r => r.Area),
            rows.GroupBy(r => r.Owner).Select(g => new Metric(g.Key, g.Count())).ToList(),
            rows.Select(r => new Metric(r.House, r.Parts)).ToList(),
            rows.Select(r => new Metric(r.House, r.Area)).ToList());
    }
}
