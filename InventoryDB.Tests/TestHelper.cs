using Microsoft.EntityFrameworkCore;
using InventoryDB.DAL.EF;

namespace InventoryDB.Tests
{
    public static class TestHelper
    {
        public static InventoryDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDB_" + System.Guid.NewGuid())
                .Options;

            return new InventoryDbContext(options);
        }
    }
}