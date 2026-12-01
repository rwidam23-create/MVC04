using MVC04.ViewModel.Members;
using MVC04.ViewModel.Plan;

namespace MVC04.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>>GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int MemberId, CancellationToken ct=default);
    }
}
