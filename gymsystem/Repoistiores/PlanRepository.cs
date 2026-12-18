using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Repoistiores
{
    public class PlanRepository : IPlanRepoistiores
    {
        private readonly GymDbContext _dbContex = new GymDbContext();
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default) 
            => await _dbContex.Plans.AsNoTracking().ToListAsync();


    }
}
