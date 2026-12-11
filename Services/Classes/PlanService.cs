using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModel;

namespace GymManagmentSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepositoriy _planRepositoriy;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(
            IPlanRepositoriy planRepositoriy,
            IMemberShipRepository memberShipRepository)
        {
            _planRepositoriy = planRepositoriy;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepositoriy.GetAllAsync(ct);

            return plans.Select(P => new PlanViewModel
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });
        }

        public async Task<EditPlanViewModel?> GetPlanToEditAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepositoriy.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            var hasCurrentMemberships = await _memberShipRepository
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberships) return null;

            return new EditPlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> EditPlanAsync(int id, EditPlanViewModel viewModel, CancellationToken ct = default)
        {
            var plan = await _planRepositoriy.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;

            var hasCurrentMemberships = await _memberShipRepository
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberships) return false;

            plan.Price = viewModel.Price;
            plan.Description = viewModel.Description;
            plan.DurationDays = viewModel.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepositoriy.UpdateAsync(ct);
            return result > 0;
        }

        public Task<IEnumerable<PlanViewModel>> GetaAllPlansAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<EditPlanViewModel> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}