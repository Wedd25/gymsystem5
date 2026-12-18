using gymsystem.Entities;

namespace gymsystem.Repoistiores
{
    public interface IPlanRepoistiores
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);


        Task<Plan>GetPlanByIdAsync(int id , CancellationToken ct = default);


    }
}
