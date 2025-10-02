using InventoryDB.Domain;
using System;
using System.Collections.Generic;

namespace InventoryDB.Domain
{
    public class User
    {
        public int UserId { get; set; } 
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }

        public Role Role { get; set; }
        public ICollection<Receipt> Receipts { get; set; }
    }
}