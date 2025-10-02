using System.Threading.Tasks;
using Xunit;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.Tests
{
    public class RoleRepositoryTests
    {
        [Fact]
        public async Task AddRole_ShouldSave()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var repo = new RoleRepository(db);
                await repo.AddAsync(new Role { RoleName = "Admin" });
                var list = await repo.GetAllAsync();
                Assert.Single(list);
            }
        }
    }
}