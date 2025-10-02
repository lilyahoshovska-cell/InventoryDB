using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class DeleteReceiptCommand : IMenuCommand
    {
        public string Key => "13";
        public string Description => "Видалити накладну";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("ID накладної: ");
            if (int.TryParse(Console.ReadLine(), out int rid))
            {
                var r = db.Receipts.Include(x => x.Items).FirstOrDefault(x => x.ReceiptId == rid);
                if (r != null)
                {
                    db.ReceiptItems.RemoveRange(r.Items);
                    db.Receipts.Remove(r);
                    db.SaveChanges();
                    Console.WriteLine("❌ Накладну видалено!");
                }
            }
        }
    }
}