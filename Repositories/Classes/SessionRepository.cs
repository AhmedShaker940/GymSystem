using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;

namespace MVC02.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .AsNoTracking()
                .Include(S => S.Trainer)
                .OrderByDescending(S => S.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(S => S.Trainer)
                .FirstOrDefaultAsync(S => S.Id == id, ct);
        }

        public async Task<bool> HasTrainerConflictAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null, CancellationToken ct = default)
        {
            return await dbContext.Sessions.AnyAsync(S =>
                S.TrainerId == trainerId &&
                S.StartDate < end &&
                S.EndDate > start &&
                (excludeSessionId == null || S.Id != excludeSessionId), ct);
        }
    }
}
