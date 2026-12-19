using MVC02.ViewModels.Session;

namespace MVC02.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);

        Task<string?> CreateSessionAsync(CreateSessionViewModel vm, CancellationToken ct = default);

        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel vm, CancellationToken ct = default);

        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
