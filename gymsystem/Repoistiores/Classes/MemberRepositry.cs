using gymsystem.Contexts;
using gymsystem.Entities;
using gymsystem.Repoistiores.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Runtime.ConstrainedExecution;

namespace gymsystem.Repoistiores.Classes
{
    public class MemberRepositry : IMemberRepositry
    {
        private readonly GymDbContext dbContext;

        public MemberRepositry(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member model, CancellationToken ct = default)
        {
            dbContext.Members.Add(model);
            return await SaveAsync(ct);

        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
    => await dbContext.Members
        .AsNoTracking()
        .AnyAsync(expression, ct);

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            dbContext.Members.Remove(member);
          return await SaveAsync(ct);

        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression, bool tracking = false, CancellationToken cancellationToken = default)
        {
            IQueryable<Member> query = dbContext.Members;
            if (!tracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(expression , cancellationToken );
        }

        //public Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression, CancellationToken cancellationToken = default)
        //{

        //}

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

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}