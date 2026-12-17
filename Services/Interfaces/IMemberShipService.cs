using MVC02.ViewModels.MemberShip;

namespace MVC02.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default);


        Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct = default);

    }
}
