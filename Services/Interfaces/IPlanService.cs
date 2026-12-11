using GymManagmentSystem.ViewModel;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetaAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<bool> EditPlanAsync(int id , EditPlanViewModel viewModel, CancellationToken ct = default);
    }
}
