using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberrerpo;

        public MemberService(IMemberRepository memberrerpo)
        {
            this.memberrerpo = memberrerpo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var memebrs = await memberrerpo.GetAllAsync(ct);

            var memberVM = memebrs.Select(x => new MemberViewModel() {
            
                Id = x.Id,
                Name = x.Name,
                Email= x.Email,
                Phone = x.Phone,
                Gender=x.Gender.ToString(),

            });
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
