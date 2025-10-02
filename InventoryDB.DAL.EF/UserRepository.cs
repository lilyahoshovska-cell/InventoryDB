using System.Threading.Tasks;
using InventoryDB.DAL;
using InventoryDB.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryDB.DAL.EF
{
    public class UserRepository : EfRepository<User>, IUserRepository
    {
        public UserRepository(InventoryDbContext db) : base(db) { }

        public Task<User> GetByUsernameAsync(string username)
        {
            return _db.Users
                      .Include(u => u.Role)
                      .FirstOrDefaultAsync(u => u.Username == username);
        }
    }
}