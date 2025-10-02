using System;
using System.Linq;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class CreateReceiptCommand : IMenuCommand
    {
        public string Key => "10";
        public string Description => "Створити накладну";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("ID користувача: ");
            if (!int.TryParse(Console.ReadLine(), out int uid)) return;

            Console.Write("ID постачальника: ");
            if (!int.TryParse(Console.ReadLine(), out int sid)) return;

            Console.WriteLine("Список статусів:");
            foreach (var st in db.ReceiptStatuses)
                Console.WriteLine($"{st.StatusId}: {st.StatusName}");
            Console.Write("ID статусу: ");
            if (!int.TryParse(Console.ReadLine(), out int statusId)) return;

            var receipt = new Receipt { UserId = uid, SupplierId = sid, StatusId = statusId, ReceiptDate = DateTime.Now };
            db.Receipts.Add(receipt);
            db.SaveChanges();

            Console.WriteLine("Додаємо товари у накладну (0 = завершити):");
            while (true)
            {
                Console.Write("ID товару: ");
                if (!int.TryParse(Console.ReadLine(), out int pid) || pid == 0) break;

                Console.Write("Кількість: ");
                if (!int.TryParse(Console.ReadLine(), out int qty)) continue;

                db.ReceiptItems.Add(new ReceiptItem { ReceiptId = receipt.ReceiptId, ProductId = pid, Quantity = qty });
                db.SaveChanges();
            }
            Console.WriteLine("✅ Накладну створено!");
        }
    }
}