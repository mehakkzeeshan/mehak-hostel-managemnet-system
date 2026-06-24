using System.Collections.Generic;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public interface IVisitorService
    {
        Task<IEnumerable<Visitor>> GetAllAsync();
        Task<Visitor?> GetByIdAsync(int id);
        Task AddAsync(Visitor visitor);
        Task UpdateAsync(Visitor visitor);
        Task DeleteAsync(int id);
    }
}
