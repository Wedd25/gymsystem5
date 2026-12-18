using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Repoistiores
{
    public class PlanRepositories : IPlanRepoistiores
    {
        private readonly GymDbContext _context;
        public PlanRepositories(GymDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
           return await _context.Plans.ToListAsync(ct);

            //_context.Plans.Update();

            //_context.MemberShips.Update();
            //_context.members.Add();

            //_context.SaveChangesAsync();



        }

        public async Task<Plan> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
         return await  _context.Plans.FindAsync([id], ct);
        }
    }
}