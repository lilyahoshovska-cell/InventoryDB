using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu.Commands
{
    public class ViewUsersCommand : IMenuCommand
    {
        public string Key => "5";
        public string Description => "Переглянути всіх користувачів";

        public void Execute(InventoryDbContext db)
        {
            var list = db.Users.Include(u => u.Role).ToList();
            Console.WriteLine("Список користувачів:");
            foreach (var u in list)
                Console.WriteLine($"- {u.UserId}: {u.Username} (роль: {u.Role.RoleName})");
        }
    }
}