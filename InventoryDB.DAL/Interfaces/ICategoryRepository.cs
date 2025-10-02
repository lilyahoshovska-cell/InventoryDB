using System.Threading.Tasks;
using InventoryDB.Domain;

namespace InventoryDB.DAL
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<bool> ExistsByNameAsync(string name);
    }
}