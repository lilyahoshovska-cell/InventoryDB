using System;
using System.Linq;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class AddProductCommand : IMenuCommand
    {
        public string Key => "7";
        public string Description => "Додати товар";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("Назва товару: ");
            var pname = Console.ReadLine();

            Console.WriteLine("Список категорій:");
            foreach (var c in db.Categories)
                Console.WriteLine($"{c.CategoryId}: {c.CategoryName}");

            Console.Write("ID категорії: ");
            if (!int.TryParse(Console.ReadLine(), out int catId)) return;

            Console.Write("Кількість: ");
            if (!int.TryParse(Console.ReadLine(), out int qty)) return;

            db.Products.Add(new Product { ProductName = pname, CategoryId = catId, Quantity = qty, DateAdded = DateTime.Now });
            db.SaveChanges();
            Console.WriteLine("✅ Товар додано!");
        }
    }
}