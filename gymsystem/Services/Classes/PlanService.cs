using AutoMapper;
using gymsystem.Repoistiores.Interface;
using gymsystem.Services.Interfaces;
using gymsystem.VuiewModels.PlanViewModels;

namespace gymsystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepoistiores _planRepoistiores;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(
            IPlanRepoistiores planRepoistiores,
            IMembershipRepository membershipRepository, IMapper mapper)
        {
            _planRepoistiores = planRepoistiores;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepoistiores.GetAllPlansAsync(ct);

            return _mapper.Map<IEnumerable<PlanViewModel>>(plans); 
            //var plansViewModel = plans.Select(p => new PlanViewModel
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Description = p.Description,
            //    Price = p.Price,
            //    DurationDays = p.DurationDays,
            //    IsActive = p.IsActive
            //});

            //return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepoistiores.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive)
            {
                return null;
            }

            var hasActiveMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == planId && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                return null;
            }

            return _mapper.Map<UpdatePlanViewModel>(plan);

            //return new UpdatePlanViewModel
            //{
            //    Name = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price
            //};
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {;
            var plan = await _planRepoistiores.GetPlanByIdAsync(id, ct);
            if (plan is null)
                return false;

            if (plan.IsActive && await HasActiveMemberShipAsync(id, ct)) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;


            return await _planRepoistiores.UpdateAsync(ct)>0;

         }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlanViewModel, CancellationToken ct = default)
        {
            var plan = await _planRepoistiores.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            bool hasActiveMembership = await HasActiveMemberShipAsync(id, ct);
            if (hasActiveMembership)
            {
                return false;
            }


            _mapper.Map(updatePlanViewModel, plan);
            plan.UpdatedAt = DateTime.UtcNow;

            //plan.Price = updatePlanViewModel.Price;
            //plan.Description = updatePlanViewModel.Description;
            //plan.DurationDays = updatePlanViewModel.DurationDays;

            var result = await _planRepoistiores.UpdateAsync(ct);
            return result > 0;
        }

        private async Task<bool> HasActiveMemberShipAsync(int id, CancellationToken ct)
        {
            return await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);
        }
    }
}