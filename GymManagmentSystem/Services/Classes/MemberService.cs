using AutoMapper;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MVC04.Repositories.Interfaces;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.Members;
using MVC04.ViewModel.Plan;

namespace MVC04.Services.Classes
{
    public class MemberService : IMemberService

    {
        
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var viewmodels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return viewmodels;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int MemberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(MemberId, now, ct);
            if (member is null) return null;
            var viewmodel= _mapper.Map<MemberDetailsViewModel>(member);
            var membership=member.MemberShips.FirstOrDefault();
            if(membership is not null)
                viewmodel.MembershipStatus=membership.Status;
            return viewmodel;
        }
    }
}
