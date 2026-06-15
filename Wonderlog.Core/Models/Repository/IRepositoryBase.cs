using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wonderlog.Core.Models.Repository
{
    public interface IRepositoryBase<T> where T : class
    {
        // Retrieves all documents from the collection
        Task<IEnumerable<T>> GetAllAsync();
        // Retrieves a single document by its ID
        Task<T?> GetByIdAsync(string id);
        // Inserts a new document into the collection
        Task CreateAsync(T entity);
        // Updates an existing document by its ID
        Task UpdateAsync(string id, T entity);
        // Deletes a document by its ID
        Task DeleteAsync(string id);
    }
}
