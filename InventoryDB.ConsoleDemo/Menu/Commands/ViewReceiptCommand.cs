using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class ViewReceiptCommand : IMenuCommand
    {
        public string Key => "11";
        public string Description => "Переглянути накладну";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("ID накладної: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var r = db.Receipts
                    .Include(x => x.User).ThenInclude(u => u.Role)
                    .Include(x => x.Supplier)
                    .Include(x => x.Status)
                    .Include(x => x.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Category)
                    .FirstOrDefault(x => x.ReceiptId == id);

                if (r != null)
                {
                    Console.WriteLine($"Накладна #{r.ReceiptId} | {r.ReceiptDate} | Статус: {r.Status.StatusName}");
                    Console.WriteLine($"Прийняв: {r.User.Username} ({r.User.Role.RoleName})");
                    Console.WriteLine($"Постачальник: {r.Supplier.SupplierName}");
                    foreach (var it in r.Items)
                        Console.WriteLine($"  - {it.Product.ProductName} x {it.Quantity} [{it.Product.Category.CategoryName}]");
                }
            }
        }
    }
}