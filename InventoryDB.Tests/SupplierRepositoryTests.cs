using System.Threading.Tasks;
using Xunit;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.Tests
{
    public class SupplierRepositoryTests
    {
        [Fact]
        public async Task AddSupplier_ShouldSave()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var repo = new SupplierRepository(db);
                await repo.AddAsync(new Supplier { SupplierName = "Metro", ContactPerson = "John Doe" });
                var list = await repo.GetAllAsync();
                Assert.Single(list);
            }
        }
    }
}