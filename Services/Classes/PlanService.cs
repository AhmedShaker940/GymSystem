using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Plan;
namespace MVC02.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMemberShipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo,IMemberShipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetPlansAsync(CancellationToken ct = default)
        {

            var plans = await planRepo.GetPlansAsync(null);

            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive,
            });
            return planVM;


        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {

            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return null;
            // You Cannot Update Plan Already has Active MemberShip
            // HaS MemmberShip or Not?
            var HasMemberShip = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShip) return null;

            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };
            return PlanVm;

        }

        

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await  planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive) return false;
            var HasMemberShip = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShip) return false;

            planDB.Price = plan.Price;
            planDB.DurationDays = plan.DurationDays;
            planDB.Description = plan.Description;
            planDB.UpdatedAt = DateTime.Now;
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0) return true;
            return false;
        }

        public async Task<bool> ToggleActivation(int id, CancellationToken ct = default)
        {
            var plan =await planRepo.GetByIdAsync(id);
            if(plan is null) return false;
            var HasMemberships = await membershipRepo.AnyAsync(M=>M.PlanId == id&&M.EndDate>DateTime.Now);
            if(HasMemberships) return false;

            //SoftDelete
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            //Save Changes
            return await planRepo.UpdateAsync(ct) > 0;
            
        }

    }
}
