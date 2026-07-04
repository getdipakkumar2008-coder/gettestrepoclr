using System;
using Microsoft.EntityFrameworkCore;

namespace MyConsoleApp
{
    public class MyDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Example of using Entity Framework Core
            using (var context = new MyDbContext())
            {
                // Database operations can be performed here
                Console.WriteLine("Hello, World! atabase operations can be performed here");
            }
        }
    }
}