using System;
using System.Linq;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class EditCategoryCommand : IMenuCommand
    {
        public string Key => "3";
        public string Description => "Редагувати категорію";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("ID категорії: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var cat = db.Categories.FirstOrDefault(c => c.CategoryId == id);
                if (cat != null)
                {
                    Console.Write("Нова назва: ");
                    var newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        cat.CategoryName = newName;
                        db.SaveChanges();
                        Console.WriteLine("✅ Категорію оновлено!");
                    }
                }
            }
        }
    }
}