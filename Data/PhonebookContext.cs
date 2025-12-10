using Microsoft.EntityFrameworkCore;
using phonebook_back.Models;

namespace phonebook_back.Data;

public class PhonebookContext : DbContext
{
    public PhonebookContext(DbContextOptions<PhonebookContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Contact> Contacts { get; set; } = null!;
    public DbSet<ContactDetail> ContactDetails { get; set; } = null!;
    public DbSet<Group> Groups { get; set; } = null!;
    public DbSet<SharedResource> SharedResources { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Contact>()
            .HasMany(c => c.Groups)
            .WithMany(g => g.Contacts);
    }
}
