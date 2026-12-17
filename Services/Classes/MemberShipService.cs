using AutoMapper;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.MemberShip;
using MVC02.Entities;

namespace MVC02.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository memberShipRepository;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Member> memberRepository;
        private readonly IPlanRepository planRepository;

        public MemberShipService(IMemberShipRepository memberShipRepository, IMapper mapper, IGenericRepository<Member> memberRepository, IPlanRepository planRepository)
        {
            this.memberShipRepository = memberShipRepository;
            this.mapper = mapper;
            this.memberRepository = memberRepository;
            this.planRepository = planRepository;
        }

        public async Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct = default)
        {

            var memberships = await memberShipRepository.GetFirstOrDefault(M => M.Id == membershipId && M.EndDate > DateTime.Now, ct);

            if (memberships == null)
                return false;
            // Logic 
            //Status = UpComing => Remove From Database
            if (memberships.StartDate > DateTime.Now)
            {
                return await memberShipRepository.DeleteAsync(memberships, ct) > 0;
            }
            else
            {
                // Keep it 
                memberships.EndDate = DateTime.Now;
                memberships.UpdatedAt = DateTime.Now;
                return await memberShipRepository.UpdateAsync(ct) > 0;

            }


        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default)
        {
            if (!await memberRepository.AnyAsync(M=> M.Id == createMemberShip.MemberId)) return false;
            var plan = await planRepository.GetByIdAsync(createMemberShip.PlanId, ct);
            if (plan == null|| !plan.IsActive) return false;

            var startDate = createMemberShip.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date) return false;
            //Check Member has another active membership
            var LatestEndDate = await memberShipRepository.GetLatestEndDateAsync(createMemberShip.MemberId, DateTime.Now, ct);
            if (LatestEndDate.HasValue && startDate < LatestEndDate.Value)
                startDate = LatestEndDate.Value;
            //Add MemberShip
            var memberShip = new MemberShip()
            {
                MemberId = createMemberShip.MemberId,
                PlanId = createMemberShip.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await memberShipRepository.AddAsync(memberShip, ct) > 0;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var memberShips = await memberShipRepository.GetAllMemberShipsWithMembersAndPlansAsync(ct: ct);

            //MemberShipViewModel mapping
            var memberShipViewModel = mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);

            return memberShipViewModel;


        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRepository.GetAllAsync(ct);
            // MEMBER -> MEMBERSELECTLISTVIEWMODEL mapping
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRepository.GetPlansAsync(P => P.IsActive==true, ct);
            // PLAN -> PLANSELECTLISTVIEWMODEL mapping
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
