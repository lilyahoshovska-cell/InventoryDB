using InventoryDB.DAL.EF;

namespace InventoryDB.ConsoleDemo.Menu
{
    public interface IMenuCommand
    {
        string Key { get; }    
        string Description { get; } 
        void Execute(InventoryDbContext db);
    }
}