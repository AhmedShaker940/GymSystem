using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
        Task<bool> PhoneExistsAsync(string phone, CancellationToken ct = default);
        Task AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default);
        Task<bool> PhoneExistsAsync(string phone, int? excludeId = null, CancellationToken ct = default);
        Task UpdateAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int id, CancellationToken ct = default);
        Task<bool> RemoveAsync(int id, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<Trainer, bool>>? exp, CancellationToken ct = default);
    }
}
