using AutoMapper;
using gymsystem.Entities;
using gymsystem.Repoistiores.Interface;
using gymsystem.Services.Interfaces;
using gymsystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging.Abstractions;

namespace gymsystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepositry _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;


        public MemberService(IMemberRepositry memberRepository , IMapper mapper , IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOld = DateOnly.FromDateTime(model.DateOfBirth) <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16); 
            if (!IsOld) return false;
            // Check Email , Check Phone 

            var emailExists =await  _memberRepository.AnyAsync(m => m.Email == model.Email, ct);
            var phoneExists =await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct);

            if(emailExists || phoneExists) return false;

            var member = _mapper.Map<CreateMemberViewModel, Member>(model);
           return await _memberRepository.AddAsync(member) > 0 ;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            var memberViewModel = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            return memberViewModel;

            //return members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.gender.ToString()
            //});
        }

        public async Task<MemberDetailsViewModel?> GetMemberDtailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembedrshipAsync(memberId, now, ct);
            if (member is null)
            {
                return null;
            }



             
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member); 
            //var memberViewModel = new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber}-{member.Address.City}-{member.Address.Country}",
            //    PlanName = member.MembersSubscriptions.FirstOrDefault()?.Plan.Name,
            //    MembershipStartDate = member.MembersSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = member.MembersSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = member.MembersSubscriptions.FirstOrDefault()?.Status,
            //};
            return memberViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {

            // Get Data [Repo]
            var member =await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, cancellationToken :ct);
            if (member is not null)
            {
                return _mapper.Map<Member, UpdateMemberViewModel>(member);
            }
            else
            {
                return null;
            }
            // Mapping 
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            // 1. Check Active Membership
            var hasActiveMembership = await _membershipRepository
                .AnyAsync(m => m.MemberId == id && m.EndDate >= DateTime.UtcNow, ct);

            if (hasActiveMembership)
                return false;

            // 2. Get and Remove Member
            var member = await _memberRepository
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken: ct);

            if (member is null)
                return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct);
            if (emailExists) return false;

            var phoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct);
            if (phoneExists) return false;

            var member = await _memberRepository.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: ct);
            if (member is null) return false;

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;

            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
