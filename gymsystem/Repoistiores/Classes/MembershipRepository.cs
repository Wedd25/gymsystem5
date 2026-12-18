using gymsystem.Contexts;
using gymsystem.Entities;
using gymsystem.Repoistiores.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gymsystem.Repoistiores.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct)
        {
            return await _dbContext.MemberShips.AnyAsync(condition, ct);
        }
    }
}