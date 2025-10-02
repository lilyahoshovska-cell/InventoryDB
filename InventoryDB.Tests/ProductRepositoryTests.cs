using System.Threading.Tasks;
using Xunit;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.Tests
{
    public class ProductRepositoryTests
    {
        [Fact]
        public async Task AddProduct_ShouldSave()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var category = new Category { CategoryName = "Food" };
                db.Categories.Add(category);
                db.SaveChanges();

                var repo = new ProductRepository(db);
                await repo.AddAsync(new Product { ProductName = "Apple", CategoryId = category.CategoryId, Quantity = 5 });
                var list = await repo.GetAllAsync();
                Assert.Single(list);
            }
        }
    }
}