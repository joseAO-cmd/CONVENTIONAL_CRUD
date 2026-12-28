namespace Crud.Domain;
public enum Role { Admin, User }
public sealed class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Role Role { get; set; } = Role.User;
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Name { get; set; } = "";
    public ICollection<House> Houses { get; set; } = new List<House>();
}
public sealed class House
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public ICollection<HousePart> Parts { get; set; } = new List<HousePart>();
}
public sealed class HousePart
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseId { get; set; }
    public House House { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public decimal Size { get; set; }
}
