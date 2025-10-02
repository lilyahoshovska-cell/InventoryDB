using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryDB.Domain
{
    public class Receipt
    {
        public int ReceiptId { get; set; }
        public int UserId { get; set; }
        public int SupplierId { get; set; }
        public int StatusId { get; set; }

        public DateTime ReceiptDate { get; set; }
        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public Supplier Supplier { get; set; }

        [ForeignKey(nameof(StatusId))]
        public ReceiptStatus Status { get; set; }

        public ICollection<ReceiptItem> Items { get; set; }
    }
}