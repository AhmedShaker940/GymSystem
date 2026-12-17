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
        private readonly IGenericRepository<MemberShip> membershipRep;
        private readonly IAttachmentService attachmentService;

        //Inject AutoMapper


        public MemberService(IMemberRepository memberrerpo, IMapper mapper, IGenericRepository<MemberShip> membershipRep, IAttachmentService attachmentService)
        {
            this.memberrerpo = memberrerpo;
            this.mapper = mapper;
            this.membershipRep = membershipRep;
            this.attachmentService = attachmentService;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            // Check Email And Phone
            if(await memberrerpo.CheckEmailPhoneAsync(M => M.Email == createMember.Email))
                return false;
            if (await memberrerpo.CheckEmailPhoneAsync(M => M.Phone == createMember.Phone))
                return false;

            // Upload Photo File

            using var stream = createMember.PhotoFile.OpenReadStream();

            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPhoto");


            //Create Member
           var member = mapper.Map<Member>(createMember);
           member.Photo = photo;
           var result = await memberrerpo.AddAsync(member,ct) > 0;
            if (!result)
            {
                // Delete Photo File
                attachmentService.Delete(photo, "MembersPhoto");
            }
            return result;

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberrerpo.GetFirstOrDefault(M=>M.Id == id,ct);
            if(member is null ) return false;

            var flag = await membershipRep.AnyAsync(M=>M.MemberId == id&&M.EndDate>DateTime.Now,ct);
            if (flag) return false;

            var result = await memberrerpo.DeleteAsync(member, ct) > 0;
            if (result&& member.Photo != null)
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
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

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await memberrerpo.GetPhotoAsync(memberId, ct);
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
           var member = await memberrerpo.GetFirstOrDefault(M=> M.Id == id,ct);
           if (member is null)
                return null;

           var MemVM = mapper.Map<UpdateMemberViewModel>(member);

            return MemVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            //Get memebr
            var member = await memberrerpo.GetFirstOrDefault(M=> M.Id == id ,ct);
            if (member is null) return false;

            //Check Email and Phone
            if(await memberrerpo.CheckEmailPhoneAsync(M=> M.Email == updateMember.Email && M.Id != id))
                return false;
            if (await memberrerpo.CheckEmailPhoneAsync(M => M.Phone == updateMember.Phone && M.Id != id))
                return false;
            //Update
            //UpdateMemberViewModel -> Member
            mapper.Map(updateMember, member);

            //UpdateAsync
            return await memberrerpo.UpdateAsync() > 0;
        }
    }
}
