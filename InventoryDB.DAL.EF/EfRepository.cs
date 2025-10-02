using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InventoryDB.DAL;

namespace InventoryDB.DAL.EF
{
    public class EfRepository<T> : IRepository<T> where T : class
    {
        protected readonly InventoryDbContext _db;

        public EfRepository(InventoryDbContext db)
        {
            _db = db;
        }

        public Task<T> GetByIdAsync(int id)
        {
            return _db.Set<T>().FindAsync(id).AsTask();
        }

        public Task<List<T>> GetAllAsync()
        {
            return _db.Set<T>().ToListAsync();
        }

        public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return _db.Set<T>().Where(predicate).ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            _db.Set<T>().Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            _db.Set<T>().Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Entity {typeof(T).Name} with id {id} not found");
            }

            _db.Set<T>().Remove(entity);
            await _db.SaveChangesAsync();
        }
    }
}