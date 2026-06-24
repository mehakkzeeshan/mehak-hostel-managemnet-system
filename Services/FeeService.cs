using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HostelManagementFrontend.Data;
using HostelManagementFrontend.Models;

namespace HostelManagementFrontend.Services
{
    public class FeeService : IFeeService
    {
        private readonly ApplicationDbContext _context;

        public FeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Fee>> GetAllAsync()
        {
            return await _context.Fees.Include(f => f.Student).ToListAsync();
        }

        public async Task<Fee?> GetByIdAsync(int id)
        {
            return await _context.Fees.Include(f => f.Student).FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task AddAsync(Fee fee)
        {
            _context.Fees.Add(fee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Fee fee)
        {
            _context.Fees.Update(fee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var fee = await _context.Fees.FindAsync(id);
            if (fee != null)
            {
                _context.Fees.Remove(fee);
                await _context.SaveChangesAsync();
            }
        }
    }
}
