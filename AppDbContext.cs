using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Person> People { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=BACK-UP;Database=EfCoreDemo;Trusted_Connection=True;");


    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Explicitly configure primary keys if needed
        modelBuilder.Entity<Book>().HasKey(b => b.Id);
        modelBuilder.Entity<Person>().HasKey(b => b.Id);
        modelBuilder.Entity<Order>().HasKey(b => b.Id);

        //relationship
        modelBuilder.Entity<Order>()
        .HasOne(o => o.Person)
        .WithMany()
        .HasForeignKey(o => o.PersonId);

        modelBuilder.Entity<Order>()
            .HasOne(b => b.Book)
            .WithMany()
            .HasForeignKey(o => o.BookId);

        //Seed callng
        DbSeed.Seed(modelBuilder);
    }
  
}

