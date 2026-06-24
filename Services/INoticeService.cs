using System.Collections.Generic;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public interface INoticeService
    {
        Task<IEnumerable<Notice>> GetAllAsync();
        Task<Notice?> GetByIdAsync(int id);
        Task AddAsync(Notice notice);
        Task UpdateAsync(Notice notice);
        Task DeleteAsync(int id);
    }
}
