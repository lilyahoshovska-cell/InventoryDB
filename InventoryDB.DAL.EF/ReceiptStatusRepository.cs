using InventoryDB.DAL;
using InventoryDB.Domain;

namespace InventoryDB.DAL.EF
{
    public class ReceiptStatusRepository : EfRepository<ReceiptStatus>, IReceiptStatusRepository
    {
        public ReceiptStatusRepository(InventoryDbContext db) : base(db) { }
    }
}