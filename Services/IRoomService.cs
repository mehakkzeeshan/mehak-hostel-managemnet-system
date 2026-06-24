using System.Collections.Generic;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task AddAsync(Room room);
        Task UpdateAsync(Room room);
        Task DeleteAsync(int id);
    }
}
