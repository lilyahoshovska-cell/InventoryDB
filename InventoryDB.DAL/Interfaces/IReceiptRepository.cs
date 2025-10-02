using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDB.DTO;

namespace InventoryDB.DAL
{
    public interface IReceiptRepository
    {
        Task<ReceiptDto> GetWithItemsAsync(int receiptId);
        Task<List<ReceiptDto>> GetAllWithInfoAsync();
    }
}