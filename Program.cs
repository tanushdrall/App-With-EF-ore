using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)   
    {
        using (var context = new AppDbContext())
        {
            var orders = await context.Orders
                .Include(o => o.Person)
                .Include(o => o.Book)
                .ToListAsync();

            foreach (var o in orders)
            {
                //Console.WriteLine($"{o.Person.Name} ordered {o.Quantity} of {o.Book.Title}");
                if (o.Person != null && o.Book != null)
                {
                    Console.WriteLine($"{o.Person.Name} ordered {o.Quantity} of {o.Book.Title}");
                }
                else
                {
                    Console.WriteLine("Order has missing Person or Book reference.");
                }
            }
        }

        //Peron Exception Handling
        try
        {
            var p1 = new Person("Alice", 30); // Valid
            var p2 = new Person("Bob", -5);   // ❌ invalid
            Console.WriteLine($"{p1.Name} is {p1.Age} years old.");
        }
        catch (Person.InvalidAgeException ex)
        {
            Console.WriteLine($"Validation failed: {ex.Message}, Value: {ex.InvalidValue}");
        }

        //Book Exception Handling
        try
        {
            //var book1 = new Book("C# in Depth", "Jon Skeet", "1990"); // Valid
            var book1 = new Book("C# in Depth", "Jon Skeet", 1990);
            Console.WriteLine($"{book1.Title} by {book1.Author}, published {book1.Year}");

            // ❌ Invalid: empty title
            var book2 = new Book("", "Robert C. Martin", 2008);
            Console.WriteLine($"{book2.Title} by {book2.Author}, published {book2.Year}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Validation failed: {ex.Message}");
        }
        
    }
}
