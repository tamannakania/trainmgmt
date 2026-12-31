using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using trainmgmt.Models;

namespace trainmgmt.Controllers
{
    public class HomeController : Controller
    {
        private readonly TrainManagementContext _context;

        public HomeController(TrainManagementContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var trains = await _context.TrainData
                .AsNoTracking()
                .ToListAsync();

            ViewBag.TotalTrains = trains.Count;

            ViewBag.TotalSeats = trains.Sum(t => t.Seats ?? 0);

            ViewBag.TrainTypes = trains
                .Where(t => !string.IsNullOrWhiteSpace(t.TrainType))
                .Select(t => t.TrainType)
                .Distinct()
                .Count();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
