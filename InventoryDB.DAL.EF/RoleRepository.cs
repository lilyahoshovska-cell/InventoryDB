using InventoryDB.DAL;
using InventoryDB.Domain;

namespace InventoryDB.DAL.EF
{
    public class RoleRepository : EfRepository<Role>, IRoleRepository
    {
        public RoleRepository(InventoryDbContext db) : base(db) { }
    }
}