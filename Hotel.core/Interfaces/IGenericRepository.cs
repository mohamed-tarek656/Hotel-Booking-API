using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.core.Interfaces
{
    public interface IGenericRepository<T>where T: class
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        // this is if i want to get as exmple products with their related category and brand  func<input,output>  input is T and output is object because i want to include any related entity
        Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
