using gymsystem.Entities;
using System.Linq.Expressions;

namespace gymsystem.Repoistiores.Interface
{
    public interface IMemberRepositry
    {
        // DataBase 
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembedrshipAsync(int id ,DateTime now, CancellationToken ct = default);


        Task<int> AddAsync(Member model, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression,  CancellationToken ct);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression,bool tracking =false , CancellationToken cancellationToken = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
