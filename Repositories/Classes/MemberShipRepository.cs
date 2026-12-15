using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext dbContext;

        //Db Connection
        public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? exp = null, CancellationToken ct = default)
        {
            //exp is null then get all else get by expression
            return exp is null ?
               await  dbContext.MemberShips.Include(x => x.Member).Include(x => x.Plan).ToListAsync(ct) 
               :
               await dbContext.MemberShips.Include(x => x.Member).Include(x => x.Plan).Where(exp).ToListAsync(ct);

        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.MemberShips.Where(M=> M.MemberId == memberId && M.EndDate > now).MaxAsync(M => (DateTime?)M.EndDate, ct);
        }
    }
}
