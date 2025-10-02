using System;
using System.Linq;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class AddUserCommand : IMenuCommand
    {
        public string Key => "4";
        public string Description => "Додати користувача";

        public void Execute(InventoryDbContext db)
        {
            Console.Write("Ім'я користувача: ");
            var username = Console.ReadLine();
            Console.Write("Пароль: ");
            var pass = Console.ReadLine();

            Console.WriteLine("Список ролей:");
            var roles = db.Roles.ToList();
            foreach (var r in roles)
                Console.WriteLine($"{r.RoleId}: {r.RoleName}");

            Console.Write("ID ролі: ");
            if (!int.TryParse(Console.ReadLine(), out int roleId)) return;

            var role = roles.FirstOrDefault(r => r.RoleId == roleId);
            if (role == null) return;

            db.Users.Add(new User { Username = username, PasswordHash = pass, RoleId = roleId });
            db.SaveChanges();
            Console.WriteLine("✅ Користувача додано!");
        }
    }
}