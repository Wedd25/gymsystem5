using System.Linq.Expressions;

namespace gymsystem.Repoistiores
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MembershipRepository , bool>> condition , CancellationToken ct );

    }
}
