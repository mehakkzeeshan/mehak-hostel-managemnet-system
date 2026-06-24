using System.Collections.Generic;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public interface IComplaintService
    {
        Task<IEnumerable<Complaint>> GetAllAsync();
        Task<Complaint?> GetByIdAsync(int id);
        Task AddAsync(Complaint complaint);
        Task UpdateAsync(Complaint complaint);
        Task DeleteAsync(int id);
    }
}
