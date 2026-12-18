using AutoMapper;
using gymsystem.Entities;
using gymsystem.Repoistiores.Interface;
using gymsystem.Services.Interfaces;
using gymsystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace gymsystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepositry _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepositry memberRepository , IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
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
    }
}
