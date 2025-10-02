using System;

namespace InventoryDB.DTO
{
    public class ReceiptItemDto
    {
        public int ReceiptItemId { get; set; }
        public int ProductId { get; set; } 
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }
    }
}