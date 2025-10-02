using InventoryDB.DAL.EF;
using InventoryDB.ConsoleDemo.Menu;
using InventoryDB.ConsoleDemo.Menu.Commands;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseSqlServer(@"Server=localhost;Database=InventoryDB;Trusted_Connection=True;")
            .Options;

        using var db = new InventoryDbContext(options);

        var menu = new MenuManager();
        menu.Register(new AddCategoryCommand());
        menu.Register(new ViewCategoriesCommand());
        menu.Register(new EditCategoryCommand());
        menu.Register(new AddUserCommand());
        menu.Register(new ViewUsersCommand());
        menu.Register(new EditUserCommand());
        menu.Register(new AddProductCommand());
        menu.Register(new ViewProductsCommand());
        menu.Register(new EditProductCommand());
        menu.Register(new CreateReceiptCommand());
        menu.Register(new ViewReceiptCommand());
        menu.Register(new UpdateReceiptStatusCommand());
        menu.Register(new DeleteReceiptCommand());

        menu.Show(db);
    }
}