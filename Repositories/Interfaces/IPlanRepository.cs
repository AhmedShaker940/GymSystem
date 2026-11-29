using Microsoft.AspNetCore.Components.Forms;
using MVC02.Entities;

namespace MVC02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct =default);
        Task<int> UpdateAsync(CancellationToken ct =default);
    }
}
