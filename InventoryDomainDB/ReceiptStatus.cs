using System;
using System.Collections.Generic;

namespace InventoryDB.Domain
{
    public class ReceiptStatus
    {
        public int StatusId { get; set; }  
        public string StatusName { get; set; }

        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }
        public ICollection<Receipt> Receipts { get; set; }
    }
}