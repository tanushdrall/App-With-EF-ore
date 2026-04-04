using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Security.Cryptography;

public static class DbSeed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>().HasData(
            new Person("Tanush", 25) { Id = 1 },
            new Person("Sumit", 30) { Id = 2 }



        //modelBuilder.Entity<Person.InvalidAgeException>().HasData(
        //new Person.InvalidAgeException("Invalid age entered", -5) 
        );

        modelBuilder.Entity<Book>().HasData(
            new Book("C# in Depth", "Jon Skeet", 2019) { Id = 1 },
            new Book("CLR via C#", "Jeffrey Richter", 2012) { Id = 2 }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order(1, 1, 2) { Id = 1, OrderDate = new DateTime(2026, 4, 3) },
            new Order(2, 2, 1) { Id = 2, OrderDate = new DateTime(2026, 4, 3) }
        );
    }

        
}

