using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.Interfaces
{
    public interface IRepository<Document, Model> 
    {
        Task<List<Model>> GetAllAsync();
        Task<Model?> GetByIdAsync(string id);
        Task<Model> CreateAsync(Model entity);
        Task<Model?> UpdateAsync(Model entity, string id);
        Task<bool> DeleteAsync(string id);
    }
}
