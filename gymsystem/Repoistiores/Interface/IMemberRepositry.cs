using gymsystem.Entities;

namespace gymsystem.Repoistiores.Interface
{
    public interface IMemberRepositry
    {
        // DataBase 
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembedrshipAsync(int id ,DateTime now, CancellationToken ct = default);
    }
}
