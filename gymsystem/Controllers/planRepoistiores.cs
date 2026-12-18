using gymsystem.Contexts;
using gymsystem.Entities;
using gymsystem.Repoistiores.Interface;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Repositories
{
    public class PlanRepository : IPlanRepoistiores
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext) => _dbContext = dbContext;

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plan
                .AsNoTracking()
                .ToListAsync(cancellationToken: ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plan.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            _dbContext.Plan.Update(plan);

            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public Task<int> UpdateAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}