using Crud.Domain;
using Microsoft.EntityFrameworkCore;
namespace Crud.Infrastructure;
public sealed class CrudDbContext(DbContextOptions<CrudDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<House> Houses => Set<House>();
    public DbSet<HousePart> HouseParts => Set<HousePart>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) => ConfigureModel(modelBuilder);
    public static void ConfigureModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnType("uuid").ValueGeneratedNever();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(16).IsRequired();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Email).HasMaxLength(254).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });
        modelBuilder.Entity<House>(e =>
        {
            e.ToTable("Houses", t =>
            {
                t.HasCheckConstraint("CK_Houses_Name", "length(trim(\"Name\")) > 0");
                t.HasCheckConstraint("CK_Houses_Address", "length(trim(\"Address\")) > 0");
            });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnType("uuid").ValueGeneratedNever();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Address).HasMaxLength(300).IsRequired();
            e.HasOne(x => x.User).WithMany(x => x.Houses).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<HousePart>(e =>
        {
            e.ToTable("HouseParts", t =>
            {
                t.HasCheckConstraint("CK_HouseParts_Name", "length(trim(\"Name\")) > 0");
                t.HasCheckConstraint("CK_HouseParts_Location", "length(trim(\"Location\")) > 0");
                t.HasCheckConstraint("CK_HouseParts_Size", "\"Size\" > 0");
            });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnType("uuid").ValueGeneratedNever();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Location).HasMaxLength(300).IsRequired();
            e.Property(x => x.Size).HasPrecision(12, 2);
            e.HasOne(x => x.House).WithMany(x => x.Parts).HasForeignKey(x => x.HouseId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
