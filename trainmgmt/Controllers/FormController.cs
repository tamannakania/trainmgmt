using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trainmgmt.Models;

namespace trainmgmt.Controllers
{
    public class FormController : Controller
    {
        private readonly TrainFormContext _context;

        public FormController(TrainFormContext context)
        {
            _context = context;
        }

        // Registration form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save passenger registration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Form form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            try
            {
                _context.Forms.Add(form);
                await _context.SaveChangesAsync();

                // Success message for homepage
                TempData["SuccessMessage"] =
                    "Registration successful! Your passenger details have been saved.";

                // Redirect to homepage instead of passenger records
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                ModelState.AddModelError("",
                    "Registration failed. Please try again.");

                return View(form);
            }
        }

        // Passenger records - available only through direct navigation
        public async Task<IActionResult> Index()
        {
            return View(await _context.Forms.ToListAsync());
        }

        // Passenger details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var passenger = await _context.Forms
                .FirstOrDefaultAsync(x => x.Pnr == id);

            if (passenger == null)
                return NotFound();

            return View(passenger);
        }

        // Edit passenger
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var passenger = await _context.Forms.FindAsync(id);

            if (passenger == null)
                return NotFound();

            return View(passenger);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Form form)
        {
            if (id != form.Pnr)
                return NotFound();

            if (!ModelState.IsValid)
                return View(form);

            _context.Update(form);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Delete confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var passenger = await _context.Forms
                .FirstOrDefaultAsync(x => x.Pnr == id);

            if (passenger == null)
                return NotFound();

            return View(passenger);
        }

        // Delete passenger
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var passenger = await _context.Forms.FindAsync(id);

            if (passenger != null)
            {
                _context.Forms.Remove(passenger);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
