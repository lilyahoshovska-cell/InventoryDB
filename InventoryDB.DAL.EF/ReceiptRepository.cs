using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InventoryDB.Domain;
using InventoryDB.DTO;

namespace InventoryDB.DAL.EF
{
    public class ReceiptRepository : EfRepository<Receipt>, IReceiptRepository
    {
        public ReceiptRepository(InventoryDbContext db) : base(db) { }

        // Отримати одну накладну з усіма деталями
        public async Task<ReceiptDto> GetWithItemsAsync(int receiptId)
        {
            return await _db.Receipts
                .Where(r => r.ReceiptId == receiptId)
                .Include(r => r.User)
                .Include(r => r.Supplier)
                .Include(r => r.Status)
                .Include(r => r.Items)
                .ThenInclude(ri => ri.Product)
                .Select(r => new ReceiptDto
                {
                    ReceiptId = r.ReceiptId,
                    Username = r.User.Username,
                    SupplierName = r.Supplier.SupplierName,
                    Status = r.Status.StatusName,
                    ReceiptDate = r.ReceiptDate,
                    Items = r.Items.Select(ri => new ReceiptItemDto
                    {
                        ReceiptItemId = ri.ReceiptItemId,
                        ProductId = ri.ProductId,
                        ProductName = ri.Product.ProductName,
                        Quantity = ri.Quantity,
                        RowInsertTime = ri.RowInsertTime,
                        RowUpdateTime = ri.RowUpdateTime
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        // Отримати всі накладні з короткою інформацією
        public async Task<List<ReceiptDto>> GetAllWithInfoAsync()
        {
            return await _db.Receipts
                .Include(r => r.User)
                .Include(r => r.Supplier)
                .Include(r => r.Status)
                .Select(r => new ReceiptDto
                {
                    ReceiptId = r.ReceiptId,
                    Username = r.User.Username,
                    SupplierName = r.Supplier.SupplierName,
                    Status = r.Status.StatusName,
                    ReceiptDate = r.ReceiptDate,
                    Items = new List<ReceiptItemDto>() // без деталізації
                })
                .ToListAsync();
        }
    }
}
