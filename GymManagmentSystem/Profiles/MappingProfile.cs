using AutoMapper;
using AutoMapper.Execution;
using MVC04.ViewModel.Members;
using GymManagmentSystem.Entities;
namespace MVC04.Profiles
    

{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        private void MapMember()
        {
            CreateMap<GymManagmentSystem.Entities.Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<GymManagmentSystem.Entities.Member, MemberDetailsViewModel>()
    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
    .ForMember(dest => dest.PlanName, opt => opt.MapFrom(s => s.MemberShips.Select(ms => ms.Plan.Name).FirstOrDefault()))
    .ForMember(dest => dest.MembershipStartDate,
        o => o.MapFrom(s => s.MemberShips.Any()
            ? s.MemberShips.First().StartDate.ToShortDateString() : null))
    .ForMember(dest => dest.MembershipEndDate,
        o => o.MapFrom(s => s.MemberShips.Any()
            ? s.MemberShips.First().EndDate.ToShortDateString() : null))
    .ForMember(dest => dest.MembershipStatus, o => o.Ignore());
        }

    }
}
