using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gymsystem.Repoistiores
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        internal int PlanId;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public DateTime EndDate { get; internal set; }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct)
        {
            return await _dbContext.MemberShips.AnyAsync(condition, ct);
        }

        public Task<bool> AnyAsync(Expression<Func<PlanRepositories, bool>> condition, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}