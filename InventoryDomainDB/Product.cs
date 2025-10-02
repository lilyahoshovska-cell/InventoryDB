using System.Collections.Generic;
using System;
using InventoryDB.Domain;

namespace InventoryDB.Domain
{
    public class Product
    {
        public int ProductId { get; set; }     
        public string ProductName { get; set; }  
        public int CategoryId { get; set; }    
        public int Quantity { get; set; }   
        public DateTime DateAdded { get; set; } 

        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }

        public Category Category { get; set; }
        public ICollection<ReceiptItem> ReceiptItems { get; set; }
    }
}