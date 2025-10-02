using System;
using System.Linq;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class UpdateReceiptStatusCommand : IMenuCommand
    {
        public string Key => "12";
        public string Description => "Оновити статус накладної";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("ID накладної: ");
            if (int.TryParse(Console.ReadLine(), out int rid))
            {
                var r = db.Receipts.FirstOrDefault(x => x.ReceiptId == rid);
                if (r != null)
                {
                    Console.WriteLine("Список статусів:");
                    foreach (var st in db.ReceiptStatuses)
                        Console.WriteLine($"{st.StatusId}: {st.StatusName}");
                    Console.Write("ID нового статусу: ");
                    if (int.TryParse(Console.ReadLine(), out int newStatus))
                    {
                        r.StatusId = newStatus;
                        db.SaveChanges();
                        Console.WriteLine("✅ Статус оновлено!");
                    }
                }
            }
        }
    }
}