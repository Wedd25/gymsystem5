using AutoMapper;
using gymsystem.Entities;
using gymsystem.ViewModels.MemberViewModels;

namespace gymsystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<Member, MemberViewModel>();
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.City}-{src.Address.Country}"))

                .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))

                .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.MembersSubscriptions.Select(M => M.Plan.Name).FirstOrDefault()))

                .ForMember(dest => dest.MembershipStartDate, 
                opt => opt.MapFrom(src => src.MembersSubscriptions.Any() ? 
                src.MembersSubscriptions.First().StartDate.ToShortDateString() : null))

            .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MembersSubscriptions.Any() ?
                src.MembersSubscriptions.First().EndDate.ToShortDateString() : null))
            
            .ForMember(dest=> dest.MembershipStatus , 
            opt => opt.MapFrom(src => src.MembersSubscriptions.Any()? src.MembersSubscriptions.First().Status: null))
            ;

        }


    }
}
