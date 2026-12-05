using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    //CLR
    public class PlansController : Controller
    {

        private readonly IPlanRepositoriy _planRepositoriy;
        private readonly IMemberShipRepository _memberShipRepository;


        public PlansController(
            IPlanRepositoriy planRepositoriy,
            IMemberShipRepository memberShipRepository
            ) // ASK CLR To Inject Object From Class Which Implement IPlanRepository
        {
            _planRepositoriy = planRepositoriy;
            _memberShipRepository = memberShipRepository;
        }


        [HttpGet] // BaseUrl/Plans/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            var plans = await _planRepositoriy.GetAllAsync(ct); 
            return View(plans); // Passing Plans To The Index View
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(int id , CancellationToken ct = default)
        {
            var plan = await _planRepositoriy.GetByIdAsync(id, ct);

            if(plan is null || plan.IsActive)
            {
                //TODO: Show Error Message
                RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now , ct);
            if (flag)
            {
                //TODO: Show Error Message

                RedirectToAction(nameof(Index));

            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> EditAsync(Plan plan, CancellationToken ct = default)
        {
            var planFromDb = await _planRepositoriy.GetByIdAsync(plan.Id, ct);

            if (planFromDb is null || planFromDb.IsActive)
            {
                //TODO: Show Error Message
                RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.Id == plan.Id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //TODO: Show Error Message

                RedirectToAction(nameof(Index));

            }
            //Apply Update
            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;
            //Save Changes
            var result = await _planRepositoriy.UpdateAsync(ct);
            if (result > 0)
            {
                //Succes message
                return RedirectToAction(nameof(Index));
            }
            
            ModelState.AddModelError(string.Empty, "Faild TO Edit Plan");
            return View(plan);
        }
    }
}
