using System.Collections.Generic;
using System.Threading.Tasks;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
    }
}
