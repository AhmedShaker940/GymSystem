using AutoMapper;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Session;

namespace MVC02.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository sessionRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMapper mapper;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IMapper mapper)
        {
            this.sessionRepository = sessionRepository;
            this.trainerRepository = trainerRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await sessionRepository.GetAllWithTrainerAsync(ct);
            return mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetByIdWithTrainerAsync(id, ct);
            if (session is null) return null;

            return mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public async Task<string?> CreateSessionAsync(CreateSessionViewModel vm, CancellationToken ct = default)
        {
            var start = vm.StartDate;
            var end = vm.EndDate;

            if (start <= DateTime.Now) return "Start date must be in the future.";
            if (end <= start) return "End date must be after the start date.";
            if (vm.Capacity is < 1 or > 25) return "Capacity must be between 1 and 25.";

            if (await trainerRepository.GetTrainerByIdAsync(vm.TrainerId, ct) is null)
                return "The selected trainer doesn't exist.";

            if (await sessionRepository.HasTrainerConflictAsync(vm.TrainerId, start, end, null, ct))
                return "This trainer already has a session at that time.";

            var session = new Session
            {
                Description = vm.Description.Trim(),
                Capacity = vm.Capacity,
                StartDate = start,
                EndDate = end,
                TrainerId = vm.TrainerId
            };

            return await sessionRepository.AddAsync(session, ct) > 0
                ? null
                : "Failed to create the session. Please try again.";
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetByIdWithTrainerAsync(id, ct);

            if (session is null || session.Status != "Upcoming") return null;

            return mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel vm, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetByIdWithTrainerAsync(id, ct);
            if (session is null) return "Session not found.";
            if (session.Status != "Upcoming") return "Only upcoming sessions can be edited.";

            var start = vm.StartDate;
            var end = vm.EndDate;

            if (start <= DateTime.Now) return "Start date must be in the future.";
            if (end <= start) return "End date must be after the start date.";

            if (await trainerRepository.GetTrainerByIdAsync(vm.TrainerId, ct) is null)
                return "The selected trainer doesn't exist.";

            if (await sessionRepository.HasTrainerConflictAsync(vm.TrainerId, start, end, id, ct))
                return "This trainer already has a session at that time.";

            session.Description = vm.Description.Trim();
            session.StartDate = start;
            session.EndDate = end;
            session.TrainerId = vm.TrainerId;
            session.UpdatedAt = DateTime.Now;

            return await sessionRepository.UpdateAsync(ct) > 0
                ? null
                : "Failed to update the session. Please try again.";
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetByIdWithTrainerAsync(id, ct);

            if (session is null || session.Status == "Ongoing") return false;

            return await sessionRepository.DeleteAsync(session, ct) > 0;
        }
    }
}
