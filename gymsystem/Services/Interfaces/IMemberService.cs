using gymsystem.ViewModels.MemberViewModels;

namespace gymsystem.Services.Interfaces
{
    public interface IMemberService
    {
        // Get all members [ id , Name , Email , Phone , Gender ]
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct =default);

        // Get member Details with plan [active , upcoming ] if exist 

        Task<MemberDetailsViewModel?> GetMemberDtailsAsync(int memberId, CancellationToken ct = default);

        // Create Member 
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        // Edit Member 
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id , CancellationToken ct  );

        // Update Member 
        Task<bool> UpdateMemberAsync(int id , UpdateMemberViewModel  model , CancellationToken ct = default);

        // Delete Member 
        Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default);


    }
}
