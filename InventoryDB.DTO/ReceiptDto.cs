using System;
using System.Collections.Generic;

namespace InventoryDB.DTO
{
    public class ReceiptDto
    {
        public int ReceiptId { get; set; }
        public string Username { get; set; }
        public string SupplierName { get; set; }
        public string Status { get; set; }
        public DateTime ReceiptDate { get; set; }
        public List<ReceiptItemDto> Items { get; set; }
    }
}