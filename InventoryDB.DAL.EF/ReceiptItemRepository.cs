using InventoryDB.DAL;
using InventoryDB.Domain;

namespace InventoryDB.DAL.EF
{
    public class ReceiptItemRepository : EfRepository<ReceiptItem>, IReceiptItemRepository
    {
        public ReceiptItemRepository(InventoryDbContext db) : base(db) { }
    }
}