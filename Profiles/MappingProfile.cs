using AutoMapper;
using MVC02.Entities;
using MVC02.ViewModels.Member;
using MVC02.ViewModels.MemberShip;
using MVC02.ViewModels.Session;

namespace MVC02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            MemberShipMapping();
            SessionMapping();

        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Country = src.City,
                    Street = src.Street,
                }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(M => M.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });

        }
        private void MemberShipMapping()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name))
                .ForMember(D => D.Status, opt => opt.MapFrom(S =>
                    S.StartDate > DateTime.Now ? "Upcoming" :
                    S.EndDate < DateTime.Now ? "Expired" : "Active"));
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(D => D.TrainerName, opt => opt.MapFrom(S => S.Trainer.Name));

            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<Trainer, TrainerSelectViewModel>();
        }

    }
}
