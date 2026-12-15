using MVC02.ViewModels.Trainer;

namespace MVC02.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel vm, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetTrainerForUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel vm, CancellationToken ct = default);
        Task<(bool Success, bool HasSessions)> DeleteTrainerAsync(int id, CancellationToken ct = default);
    }
}
