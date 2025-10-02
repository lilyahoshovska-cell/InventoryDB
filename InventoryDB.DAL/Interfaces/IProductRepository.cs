using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDB.Domain;

namespace InventoryDB.DAL
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<List<Product>> GetByCategoryAsync(int categoryId);
    }
}