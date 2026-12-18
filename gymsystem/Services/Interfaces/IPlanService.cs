using gymsystem.VuiewModels.PlanViewModels;

namespace gymsystem.Services.Interfaces
{
    public interface IPlanService
    {
        // Get All Plans 

        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        // Get Plan Tp Update 
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId,CancellationToken ct = default);

        // Update Plan 
        Task<bool> UpdatePlanAsync(int id , UpdatePlanViewModel updatePlanViewModel , CancellationToken ct = default);

        // Toggle Status ==> bool
        Task<bool> ToggleStatusAsync(int id, CancellationToken ct );

    }
}
