using System.Threading.Tasks;
using Xunit;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.Tests
{
    public class UserRepositoryTests
    {
        [Fact]
        public async Task AddUser_ShouldSave()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var role = new Role { RoleName = "Receiver" };
                db.Roles.Add(role);
                db.SaveChanges();

                var repo = new UserRepository(db);
                await repo.AddAsync(new User { Username = "test", PasswordHash = "123", RoleId = role.RoleId });
                var u = await repo.GetByUsernameAsync("test");

                Assert.NotNull(u);
                Assert.Equal("Receiver", u.Role.RoleName);
            }
        }
    }
}