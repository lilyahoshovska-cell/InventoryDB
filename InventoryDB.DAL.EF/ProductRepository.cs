using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDB.DAL;
using InventoryDB.Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace InventoryDB.DAL.EF
{
    public class ProductRepository : EfRepository<Product>, IProductRepository
    {
        public ProductRepository(InventoryDbContext db) : base(db) { }

        public Task<List<Product>> GetByCategoryAsync(int categoryId)
        {
            return _db.Products
                      .Where(p => p.CategoryId == categoryId)
                      .ToListAsync();
        }
    }
}