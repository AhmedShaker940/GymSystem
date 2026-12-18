using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.AnalyticalModels;

namespace MVC02.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMemberShipRepository memberShipRepository;
        private readonly IPlanRepository planRepository;

        public AnalyticalService(IMemberRepository memberRepository, ITrainerRepository trainerRepository, IMemberShipRepository memberShiftRepository, IPlanRepository planRepository)
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.memberShipRepository = memberShipRepository;
            this.planRepository = planRepository;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var activeplans = await planRepository.GetPlansAsync(P=>P.IsActive,ct);
            return new AnalyticalViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(m => m.PlanSubscription.Any(S=> S.StartDate<=DateTime.Now&&S.EndDate>DateTime.Now), ct),
                ActivePlans = activeplans.Count(),
            };

        }
    }
}
