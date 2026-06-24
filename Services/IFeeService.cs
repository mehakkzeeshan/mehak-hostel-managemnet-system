using System.Collections.Generic;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public interface IFeeService
    {
        Task<IEnumerable<Fee>> GetAllAsync();
        Task<Fee?> GetByIdAsync(int id);
        Task AddAsync(Fee fee);
        Task UpdateAsync(Fee fee);
        Task DeleteAsync(int id);
    }
}
