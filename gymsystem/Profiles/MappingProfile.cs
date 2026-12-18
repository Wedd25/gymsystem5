using AutoMapper;
using gymsystem.Entities;
using gymsystem.ViewModels.MemberViewModels;
using gymsystem.ViewModels.TrainerViewModels;
using gymsystem.VuiewModels.PlanViewModels;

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
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore()) ;

            CreateMap<CreateMemberViewModel, Member>()
    .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)))
    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
    {
        BuildingNumber = src.BuildingNumber,
        City = src.City,
        Country = src.Street
    }));


            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Address.Country));


            CreateMap<UpdateMemberViewModel, Member>()
                //.ForMember(dest => dest.Address, opt => opt.MapFrom(src => src));
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Country = src.Country;


                });


            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address != null
                    ? $"{src.Address.BuildingNumber}-{src.Address.City}-{src.Address.Country}"
                    : string.Empty));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Country = src.Country 
                }));

                CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address != null ? src.Address.BuildingNumber : 0))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address != null ? src.Address.City : string.Empty))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Address != null ? src.Address.Country : string.Empty));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .AfterMap((src, dest) =>
                {
                    if (dest.Address is null)
                        dest.Address = new Address();

                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Country = src.Country;
                });
        }



    }
}
