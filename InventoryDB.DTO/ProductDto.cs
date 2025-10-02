using System;

namespace InventoryDB.DTO
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public int Quantity { get; set; }
        public DateTime DateAdded { get; set; }
    }
}
