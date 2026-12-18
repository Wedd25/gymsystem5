using gymsystem.Entities;

namespace gymsystem.Repoistiores.Interface
{
    public interface IPlanRepoistiores
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);


        Task<Plan>GetPlanByIdAsync(int id , CancellationToken ct = default);

        Task<int> UpdateAsync(Plan plan, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
