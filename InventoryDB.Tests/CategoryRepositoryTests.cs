using Xunit;
using InventoryDB.Domain;
using InventoryDB.DAL.EF;

namespace InventoryDB.Tests
{
    public class CategoryRepositoryTests
    {
        [Fact]
        public async System.Threading.Tasks.Task AddCategory_ShouldAdd()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var repo = new CategoryRepository(db);
                await repo.AddAsync(new Category { CategoryName = "Drinks" });
                var list = await repo.GetAllAsync();
                Assert.Single(list);
            }
        }
    }
}