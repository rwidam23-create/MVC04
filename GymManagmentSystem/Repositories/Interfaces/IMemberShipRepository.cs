using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace MVC03.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool>AnyAsync(Expression<Func<MemberShip, bool>> predicate,CancellationToken ct=default);
    }
}
