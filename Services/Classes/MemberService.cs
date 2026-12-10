using AutoMapper;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberrerpo;
        private readonly IMapper mapper;

        //Inject AutoMapper
        public MemberService(IMemberRepository memberrerpo, IMapper mapper)
        {
            this.memberrerpo = memberrerpo;
            this.mapper = mapper;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            // Check Email And Phone
            if(await memberrerpo.CheckEmailPhoneAsync(M => M.Email == createMember.Email))
                return false;
            if (await memberrerpo.CheckEmailPhoneAsync(M => M.Phone == createMember.Phone))
                return false;
            //Create Member
           var member = mapper.Map<Member>(createMember);
           var result = await memberrerpo.AddAsync(member,ct) > 0;
           return result;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var memebrs = await memberrerpo.GetAllAsync(ct);

            //Auto Mapping

            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(memebrs);
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberrerpo.GetByIdAsync(id,ct);
            if (member == null) return null;
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.Country}"

            };
            return memberVM;

        }
    }
}
