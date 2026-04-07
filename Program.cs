using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new AppDbContext();
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n--- Orders Menu ---");
           // Console.WriteLine("1. Show Persons");
           // Console.WriteLine("2. Show Books");
            Console.WriteLine("1. Show Orders");
            Console.WriteLine("2. Add Order");
            Console.WriteLine("3. Update Order");
            Console.WriteLine("4. Delete Order");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                //case "1":
                //    var people = await context.People.ToListAsync();
                //    Console.WriteLine("\n--- Persons ---");
                //    foreach (var p in people)
                //    {
                //        Console.WriteLine($"{p.Name}, Age: {p.Age}");
                //    }
                //    break;3


                //case "2":
                //    var books = await context.Books.ToListAsync();
                //    Console.WriteLine("\n--- Books ---");
                //    foreach (var book in books)
                //        Console.WriteLine($"{book.Title} by {book.Author}, published {book.Year}");
                //    break;

                case "1":  //READ
                var orders = await context.Orders
                    .Include(o => o.Person)
                    .Include(o => o.Book)
                    .ToListAsync();

                    Console.WriteLine("\n---Orders----");   
                foreach (var o in orders)
                        Console.WriteLine($"Order {o.Id}: {o.Person?.Name} ordered {o.Book?.Title}");
                    break;

                case "2": //create

                    //Console.Write("Enter Person ID: ");
                    //int personId = int.Parse(Console.ReadLine());
                    //Console.Write("Enter Book ID: ");
                    //int bookId = int.Parse(Console.ReadLine());

                    //var newOrder = new Order { PersonId = personId, BookId = bookId};
                    //context.Orders.Add(newOrder);
                    //await context.SaveChangesAsync();
                    //Console.WriteLine("Order added successfully.");
                    //break;


                    Console.WriteLine("Enter Person ID: ");
                    int personId = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Book ID: ");   
                    int bookId = int.Parse(Console.ReadLine());
                    Console.Write("Enter Quantity: ");
                    int quantity = int.Parse(Console.ReadLine());

                    var newOrder = new Order(personId, bookId, quantity);
                    context.Orders.Add(newOrder);
                    await context.SaveChangesAsync();   
                    Console.WriteLine("Order added successfully.");
                    break;

                case "3": //UPDATE
                    Console.Write("Enter Order ID to update: ");
                    int updateId = int.Parse(Console.ReadLine());
                    var orderToUpdate = await context.Orders.FindAsync(updateId);

                    if (orderToUpdate !=null)
                    {
                        Console.Write("Enter new Person ID: ");
                        orderToUpdate.PersonId = int.Parse(Console.ReadLine());
                        Console.Write("Enter new Book ID: ");
                        orderToUpdate.BookId = int.Parse(Console.ReadLine());
                        await context.SaveChangesAsync();
                        Console.WriteLine("Order updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Order not found.");
                    }
                    break;

                 case "4": //DELETE
                    Console.Write("Enter Order ID to delete: ");
                    int deleteId = int.Parse(Console.ReadLine());
                    var orderToDelete = await context.Orders.FindAsync(deleteId);
                    if (orderToDelete != null)
                    {
                        context.Orders.Remove(orderToDelete);
                        await context.SaveChangesAsync();
                        Console.WriteLine("Order deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Order not found.");
                    }
                    break;

                 case "5":
                    exit = true;
                    Console.WriteLine("Exiting...");
                    break;

                 default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

            //Peron Exception Handling
            //try
            //{
            //    var p1 = new Person("Alice", 30); // Valid
            //    var p2 = new Person("Bob", -5);   // ❌ invalid
            //    Console.WriteLine($"{p1.Name} is {p1.Age} years old.");
            //}
            //catch (Person.InvalidAgeException ex)
            //{
            //    Console.WriteLine($"Validation failed: {ex.Message}, Value: {ex.InvalidValue}");
            //}

            ////Book Exception Handling
            //try
            //{
            //    //var book1 = new Book("C# in Depth", "Jon Skeet", "1990"); // Valid
            //    var book1 = new Book("C# in Depth", "Jon Skeet", 1990);
            //    Console.WriteLine($"{book1.Title} by {book1.Author}, published {book1.Year}");

            //    // ❌ Invalid: empty title
            //    var book2 = new Book("", "Robert C. Martin", 2008);
            //    Console.WriteLine($"{book2.Title} by {book2.Author}, published {book2.Year}");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Validation failed: {ex.Message}");
            //}

        }
        
    }
}
