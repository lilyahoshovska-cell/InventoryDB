using System;
using System.Linq;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class EditUserCommand : IMenuCommand
    {
        public string Key => "6";
        public string Description => "Редагувати користувача";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("ID користувача: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var user = db.Users.FirstOrDefault(u => u.UserId == id);
                if (user != null)
                {
                    Console.Write("Нове ім'я (Enter щоб залишити): ");
                    var newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        user.Username = newName;

                    Console.Write("ID нової ролі (Enter щоб залишити): ");
                    var roleInput = Console.ReadLine();
                    if (int.TryParse(roleInput, out int newRoleId))
                        user.RoleId = newRoleId;

                    db.SaveChanges();
                    Console.WriteLine("✅ Користувача оновлено!");
                }
            }
        }
    }
}