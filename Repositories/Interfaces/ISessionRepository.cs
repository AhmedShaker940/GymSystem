using MVC02.Entities;

namespace MVC02.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);

        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);

        Task<bool> HasTrainerConflictAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null, CancellationToken ct = default);
    }
}
