using System;
using System.Linq;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class ViewCategoriesCommand : IMenuCommand
    {
        public string Key => "2";
        public string Description => "Переглянути всі категорії";

        public void Execute(InventoryDbContext db)
        {
            var list = db.Categories.ToList();
            Console.WriteLine("Список категорій:");
            foreach (var c in list)
                Console.WriteLine($"- {c.CategoryId}: {c.CategoryName}");
        }
    }
}