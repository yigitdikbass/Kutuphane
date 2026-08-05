using Core.Entities; // User burada olduðu için bu namespace þart
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Purchase> Purchases { get; set; } // Satýn alma tablosu eklendi
    public DbSet<Category> Categories { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; } // Ýstek listesi tablosu eklendi

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().ToTable("Students");
        modelBuilder.Entity<Book>().ToTable("Books");
        modelBuilder.Entity<Loan>().ToTable("Loans");
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Purchase>().ToTable("Purchases"); // Satýn alma tablo konfigürasyonu eklendi
        modelBuilder.Entity<Category>().ToTable("Categories");
        modelBuilder.Entity<Message>().ToTable("Messages");
        modelBuilder.Entity<AuditLog>().ToTable("AuditLogs");
        modelBuilder.Entity<Wishlist>().ToTable("Wishlists"); // Ýstek listesi tablo konfigürasyonu eklendi
    }
}