using DataAccess_Tier.IRepositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_Tier.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly StudentDBContext _context;
        private DbSet<T> table;

        public GenericRepository(StudentDBContext context)
        {
            _context = context;
            table = context.Set<T>();
        }
      
        public async Task<List<T>> GetAllAsync()
        {
            return await table.ToListAsync();
        }
       
        public async Task<T> GetByIdAsync(object id)
        {
            return await table.FindAsync(id);
        }
        
        public async Task InsertAsync(T obj)
        {           
            await table.AddAsync(obj);
        }
        
        public void UpdateAsync(T obj)
        { 
            table.Attach(obj);
            _context.Entry(obj).State =  EntityState.Modified;
        }
       
        public async Task DeleteAsync(object id)
        {
            T existing = await table.FindAsync(id);
             table.Remove(existing);
        }
       
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
