using System;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class AddCategoryCommand : IMenuCommand
    {
        public string Key => "1";
        public string Description => "Додати категорію";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("Назва категорії: ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name))
            {
                db.Categories.Add(new Category { CategoryName = name });
                db.SaveChanges();
                Console.WriteLine("✅ Категорію додано!");
            }
        }
    }
}