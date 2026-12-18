using gymsystem.Entities;
using System.Linq.Expressions;

namespace gymsystem.Repoistiores.Interface
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct);
    }
}
