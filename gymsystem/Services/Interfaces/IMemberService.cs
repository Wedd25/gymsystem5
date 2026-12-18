using gymsystem.ViewModels.MemberViewModels;

namespace gymsystem.Services.Interfaces
{
    public interface IMemberService
    {
        // Get all members [ id , Name , Email , Phone , Gender ]
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct =default);

        // Get member Details with plan [active , upcoming ] if exist 

        Task<MemberDetailsViewModel?> GetMemberDtailsAsync(int memberId, CancellationToken ct = default);

    }
}
