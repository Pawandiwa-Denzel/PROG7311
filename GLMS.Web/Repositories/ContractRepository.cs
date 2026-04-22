using Microsoft.EntityFrameworkCore;
using GLMS.Web.Data;
using GLMS.Web.Models;

namespace GLMS.Web.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private readonly AppDbContext _context;

        public ContractRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Contract>> GetAllAsync()
        {
            return await _context.Contracts
                .Include(c => c.Client) // 🔥 IMPORTANT FIX
                .ToListAsync();
        }

        public List<Client> GetClients()
        {
            return _context.Clients.ToList();
        }

        public async Task<Contract> GetByIdAsync(int id)
        {
            return await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Contract contract)
        {
            _context.Contracts.Add(contract);

            var result = await _context.SaveChangesAsync();

            System.Diagnostics.Debug.WriteLine("DB SAVE RESULT: " + result);
        }
    }
}