using System.Threading.Tasks;
using Xunit;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryDB.Tests
{
    public partial class NegativeTests
    {
        [Fact]
        public async Task Add_InvalidCategory_ShouldThrow()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var repo = new CategoryRepository(db);

                var badCategory = new Category { CategoryName = null };

                await Assert.ThrowsAsync<DbUpdateException>(
                    async () => await repo.AddAsync(badCategory)
                );
            }
        }
    }
}