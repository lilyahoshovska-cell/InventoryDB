using System;
using System.Collections.Generic;

namespace InventoryDB.Domain
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public DateTime RowInsertTime { get; set; } = DateTime.Now;
        public DateTime? RowUpdateTime { get; set; } = null;

        public ICollection<Product> Products { get; set; }
    }
}
