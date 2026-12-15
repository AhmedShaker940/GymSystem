using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Trainer;

namespace MVC02.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepo;

        public TrainerService(ITrainerRepository trainerRepo)
        {
            this.trainerRepo = trainerRepo;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Gender = t.Gender.ToString(),
                DateOfBirth = t.DateOfBirth.ToString(),
                Address = $"{t.Address.BuildingNumber}-{t.Address.Street}-{t.Address.Country}",
                Specialties = t.Speciality.ToString(),
                HireDate = t.CreatedAt
            });
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Address = $"{trainer.Address.BuildingNumber}-{trainer.Address.Street}-{trainer.Address.Country}",
                Specialties = trainer.Speciality.ToString(),
                HireDate = trainer.CreatedAt
            };
        }
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel vm, CancellationToken ct = default)
        {
            if (await trainerRepo.EmailExistsAsync(vm.Email, ct)) return false;
            if (await trainerRepo.PhoneExistsAsync(vm.Phone, ct)) return false;

            var trainer = new Trainer
            {
                Name = vm.Name,
                Email = vm.Email,
                Phone = vm.Phone,
                DateOfBirth = vm.DateOfBirth,
                Gender = vm.Gender,
                Speciality = vm.Specialties,
                Address = new Address
                {
                    BuildingNumber = vm.BuildingNumber,
                    Street = vm.Street,
                    Country = vm.City
                }
            };

            await trainerRepo.AddAsync(trainer, ct);
            return true;
        }
        public async Task<TrainerToUpdateViewModel?> GetTrainerForUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return null;

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Speciality,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.Country
            };
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel vm, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return false;

            if (await trainerRepo.EmailExistsAsync(vm.Email, id, ct)) return false;
            if (await trainerRepo.PhoneExistsAsync(vm.Phone, id, ct)) return false;

            trainer.Email = vm.Email;
            trainer.Phone = vm.Phone;
            trainer.Speciality = vm.Specialties;
            trainer.Address.BuildingNumber = vm.BuildingNumber;
            trainer.Address.Street = vm.Street;
            trainer.Address.Country = vm.City;

            await trainerRepo.UpdateAsync(trainer, ct);
            return true;
        }
        public async Task<(bool Success, bool HasSessions)> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            if (await trainerRepo.HasSessionsAsync(id, ct))
                return (false, true);

            var removed = await trainerRepo.RemoveAsync(id, ct);
            return (removed, false);
        }
    }
}
