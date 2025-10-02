using System;
using System.Collections.Generic;
using System.Linq;
using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu
{
    public class MenuManager
    {
        private readonly List<IMenuCommand> _commands = new();

        public void Register(IMenuCommand command) => _commands.Add(command);

        public void Show(InventoryDbContext db)
        {
            while (true)
            {
                Console.WriteLine("\n=== InventoryDB Demo ===");
                foreach (var cmd in _commands)
                    Console.WriteLine($"{cmd.Key}) {cmd.Description}");
                Console.WriteLine("0) Вихід");
                Console.Write("\nВаш вибір: ");

                var input = Console.ReadLine();
                if (input == "0") break;

                var command = _commands.FirstOrDefault(c => c.Key == input);
                if (command != null)
                    command.Execute(db);
                else
                    Console.WriteLine("⚠️ Невірний вибір!");
            }
        }
    }
}