using InventoryDB.DAL;
using InventoryDB.Domain;

namespace InventoryDB.DAL.EF
{
    public class SupplierRepository : EfRepository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(InventoryDbContext db) : base(db) { }
    }
}