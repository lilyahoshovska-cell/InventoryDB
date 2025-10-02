using System;

namespace InventoryDB.Domain
{
    public class ReceiptItem
    {
        public int ReceiptItemId { get; set; }
        public int ReceiptId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }

        public Receipt Receipt { get; set; }
        public Product Product { get; set; }
    }
}