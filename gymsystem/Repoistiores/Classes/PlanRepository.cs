using gymsystem.Contexts;
using gymsystem.Entities;
using gymsystem.Repoistiores.Interface;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Repoistiores.Classes
{
    public class PlanRepositories : IPlanRepoistiores
    {
        private readonly GymDbContext _context;

        public PlanRepositories(GymDbContext context) => _context = context;

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _context.Plan
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plan.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync( CancellationToken ct = default)
        {

            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}