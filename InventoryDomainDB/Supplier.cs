using System;
using System.Collections.Generic;

namespace InventoryDB.Domain
{
    public class Supplier
    {
        public int SupplierId { get; set; }  
        public string SupplierName { get; set; } 
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }

        public ICollection<Receipt> Receipts { get; set; }
    }
}