using System;
using System.Linq;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class EditProductCommand : IMenuCommand
    {
        public string Key => "9";
        public string Description => "Редагувати товар";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("ID товару: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var prod = db.Products.FirstOrDefault(p => p.ProductId == id);
                if (prod != null)
                {
                    Console.Write("Нова назва (Enter щоб залишити): ");
                    var newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        prod.ProductName = newName;

                    Console.Write("Нова кількість (Enter щоб залишити): ");
                    var qtyInput = Console.ReadLine();
                    if (int.TryParse(qtyInput, out int newQty))
                        prod.Quantity = newQty;

                    db.SaveChanges();
                    Console.WriteLine("✅ Товар оновлено!");
                }
            }
        }
    }
}