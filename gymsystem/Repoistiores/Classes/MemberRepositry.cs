using gymsystem.Contexts;
using gymsystem.Entities;
using gymsystem.Repoistiores.Interface;
using Microsoft.EntityFrameworkCore;

namespace gymsystem.Repoistiores.Classes
{
    public class MemberRepositry : IMemberRepositry
    {
        private readonly GymDbContext dbContext;

        public MemberRepositry(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
            => await dbContext.Members.AsNoTracking().ToListAsync(ct);

        public Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembedrshipAsync(int id, CancellationToken ct = default)
            => GetMemberByIdWithCurrentOrUpcomingMembedrshipAsync(id, DateTime.UtcNow, ct);

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembedrshipAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking()
                .Include(m => m.MembersSubscriptions
                    .Where(ms => ms.EndDate > now)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}