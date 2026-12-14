using System;
using System.Linq;
using System.Collections;

namespace ConsoleApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
                new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 30 },
                new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
                new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 300 },
                new Product { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
                new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 400 }
            };

            var orders = new List<Order>
            {
                new Order { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
                new Order { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 3 },
                new Order { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 2 },
                new Order { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
                new Order { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 2 },
                new Order { Id = 6, CustomerName = "John", ProductId = 2, Quantity = 5 },
                new Order { Id = 7, CustomerName = "Alex", ProductId = 5, Quantity = 1 }
            };

            Console.WriteLine("Task1:");
            var task1 = products.Where(x => x.Price > 100).OrderByDescending(x => x.Price);
            foreach(var item in task1)
            {
                Console.Write(item.Price + " ");
            }
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("Task2:");
            var task2 = products.OrderBy(x => x.Name);
            foreach(var item in task2)
            {
                Console.Write(item.Name + " ");
            }
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("Task3:");
            var task3 = orders.Select(x => x.CustomerName).Distinct();
            foreach(var item in task3)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("Task4:");
            var task4 = products.GroupBy(x => x.Category).Select(x => new
            {
                Category = x.Key,
                Count = x.Count(),
                AveragePrice = x.Average(x => x.Price)
            });
            foreach(var item in task4)
            {
                Console.WriteLine($"Category: {item.Category}, Quantity: {item.Count}, Avg price: {item.AveragePrice}");
            }
            
            Console.WriteLine();
            Console.WriteLine("Task5:");
            var task5 = products.Join(orders, p => p.Id, o => o.ProductId, (p, o) => new
            {
                o.CustomerName,
                pName = p.Name,
                o.Quantity,
                Price = o.Quantity * p.Price
            });
            foreach(var item in task5)
            {
            Console.WriteLine($"Customer name: {item.CustomerName}, Product name: {item.pName}, Quantity: {item.Quantity}, Price: {item.Price}");
            }

            Console.WriteLine();
        }
    }
}