using System;
using System.Collections.Generic;

namespace InventoryDB.Domain
{
    public class Role
    {
        public int RoleId { get; set; }    
        public string RoleName { get; set; }

        public DateTime RowInsertTime { get; set; }
        public DateTime? RowUpdateTime { get; set; }

        public ICollection<User> Users { get; set; }
    }

}