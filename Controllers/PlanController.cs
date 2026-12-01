using GYMSystem_Part03.Context;
using GYMSystem_Part03.Entites;
using GYMSystem_Part03.Repositories;
using GYMSystem_Part03.Repositories.Classes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GYMSystem_Part03.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepository;
        private readonly IMemberShipRepository memberShipRepository;

        public PlanController(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            this.planRepository = planRepository;
            this.memberShipRepository = memberShipRepository;
        }

        public async Task<IActionResult> Index()
        {
            var Plans = await planRepository.GetAllPlansAsync();
            return View(Plans);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
                // Error Message
                return RedirectToAction("Index");

            var HasMemberShip = await memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (HasMemberShip)
                // Error Message
                return RedirectToAction("Index");

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Plan plan, CancellationToken ct = default)
        {
            var palnDB = await planRepository.GetPlanByIdAsync(plan.Id, ct);

            if (palnDB == null || !palnDB.IsActive)
                // Error Message
                return RedirectToAction("Index");

            var HasMemberShip = await memberShipRepository.AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct);

            if (HasMemberShip)
                // Error Message
                return RedirectToAction("Index");

            palnDB.Price = plan.Price;
            palnDB.Description = plan.Description;
            palnDB.DurationDays = plan.DurationDays;
            palnDB.UpdatedAt = DateTime.Now;

            var result = await planRepository.UpdateAsync(ct);

            if (result > 0)
                // Success Message
                return RedirectToAction("Index");

            ModelState.AddModelError(string.Empty, "An error occurred while updating the plan. Please try again.");

            return View(plan);
        }
    }
}
