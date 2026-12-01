using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using MVC04.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC04.Repositories.Classes
{
   
    public class MemberRepository : IMemberRepository
    {
        
        private readonly GymDBContext _dbContext;
        public MemberRepository(GymDBContext dBContext)
        {
            
            _dbContext= dBContext;
        }

        public async Task<Member> FirstOrDefaultAsync(Expression<Func<Member, bool>> Predicate, bool Tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query=Tracking?_dbContext.Members:_dbContext.Members.AsNoTracking();
            return await  query.FirstOrDefaultAsync(Predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int MemberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.MemberShips.Where(mp => mp.EndDate > DateTime.Now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == MemberId,ct);
            
        }
    }
}
