using gymsystem.Entities;
using System.Linq.Expressions;

namespace gymsystem.Repoistiores
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct);
    }
}
