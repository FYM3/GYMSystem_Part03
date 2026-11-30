using GYMSystem_Part03.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYMSystem_Part03.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDBContext context = new GymDBContext();

        public async Task<IActionResult> Index()
        {
            var Plans = await context.Plans.ToListAsync();
            return View(Plans);
        }
    }
}
