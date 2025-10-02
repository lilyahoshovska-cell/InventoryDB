using System.Threading.Tasks;
using InventoryDB.Domain;

namespace InventoryDB.DAL
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
    }
}