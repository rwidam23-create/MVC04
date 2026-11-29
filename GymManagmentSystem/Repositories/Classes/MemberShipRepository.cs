using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using MVC03.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC03.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDBContext _dBContext;

        public MemberShipRepository(GymDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _dBContext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
