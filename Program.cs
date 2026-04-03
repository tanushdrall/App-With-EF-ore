using Microsoft.EntityFrameworkCore;
using System;

class Program
{
    static void Main()
    {
        using (var context = new AppDbContext())
        {
            var orders = context.Orders
                .Include(o => o.Person)
                .Include(o => o.Book)
                .ToList();

            foreach (var o in orders)
            {
                Console.WriteLine($"{o.Person.Name} ordered {o.Quantity} of {o.Book.Title}");
            }
        }

    }
}