using System.Threading.Tasks;
using Xunit;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.Tests
{
    public class ReceiptStatusRepositoryTests
    {
        [Fact]
        public async Task AddStatus_ShouldSave()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var repo = new ReceiptStatusRepository(db);
                await repo.AddAsync(new ReceiptStatus { StatusName = "Pending" });
                var list = await repo.GetAllAsync();
                Assert.Single(list);
            }
        }
    }
}