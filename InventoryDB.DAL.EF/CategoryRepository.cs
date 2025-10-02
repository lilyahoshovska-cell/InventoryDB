using System.Threading.Tasks;
using InventoryDB.DAL;
using InventoryDB.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryDB.DAL.EF
{
    public class CategoryRepository : EfRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(InventoryDbContext db) : base(db) { }

        public Task<bool> ExistsByNameAsync(string name)
        {
            return _db.Categories.AnyAsync(c => c.CategoryName == name);
        }
    }
}