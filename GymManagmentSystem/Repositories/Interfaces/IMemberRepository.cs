using GymManagmentSystem.Entities;
using System.Collections;
using System.Linq.Expressions;

namespace MVC04.Repositories.Interfaces
{
    public interface IMemberRepository
    {
       Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> Predicate, bool Tracking = false, CancellationToken ct=default);
        Task<Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int MemberId, DateTime now, CancellationToken ct = default);
    }
}
