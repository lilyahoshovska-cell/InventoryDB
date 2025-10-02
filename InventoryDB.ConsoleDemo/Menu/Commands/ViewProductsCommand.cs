using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class ViewProductsCommand : IMenuCommand
    {
        public string Key => "8";
        public string Description => "Переглянути всі товари";

        public void Execute(InventoryDbContext db)
        {
            var list = db.Products.Include(p => p.Category).ToList();
            Console.WriteLine("Список товарів:");
            foreach (var p in list)
                Console.WriteLine($"- {p.ProductId}: {p.ProductName} (Категорія: {p.Category.CategoryName}, Кількість: {p.Quantity})");
        }
    }
}