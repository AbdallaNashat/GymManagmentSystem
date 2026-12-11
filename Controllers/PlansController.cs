using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    //CLR
    public class PlansController : Controller
    {

        private readonly IPlanRepositoriy _planRepositoriy;
        private readonly IMemberShipRepository _memberShipRepository;

        private readonly IPlanService _planService;

        public PlansController(
            IPlanService planService
            ) // ASK CLR To Inject Object From Class Which Implement IPlanRepository
        {

            _planService = planService;
        }


        [HttpGet] // BaseUrl/Plans/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModel = await _planService.GetaAllPlansAsync(ct);
            return View(planViewModel); 
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(int id , CancellationToken ct = default)
        {
           

            var planViewModel = await _planService.GetPlanByIdAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This Paln Can't Be Updated";
                return RedirectToAction("Index");
            }
            return View(planViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> EditAsync(int id,EditPlanViewModel plan, CancellationToken ct = default)
        {

            //Check Data
            if(!ModelState.IsValid) return View(plan);// Server Side Validation
         
            
            ModelState.AddModelError(string.Empty, "Faild TO Edit Plan");
            return View(plan);
        }
    }
}
