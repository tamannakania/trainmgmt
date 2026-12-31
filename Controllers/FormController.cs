using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trainmgmt.Models;

namespace trainmgmt.Controllers
{
    public class FormController : Controller
    {
        private readonly TrainFormContext _context;

        // Constructor injection: ASP.NET Core supplies the configured database context.
        public FormController(TrainFormContext context)
        {
            _context = context;
        }

        // GET: /Form
        // Display all passenger registrations.
        public async Task<IActionResult> Index()
        {
            var forms = await _context.Forms
                .AsNoTracking()
                .OrderByDescending(form => form.Pnr)
                .ToListAsync();

            return View(forms);
        }

        // GET: /Form/Create
        // Display the registration form.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Form/Create
        // Save a passenger registration.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Form form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            _context.Forms.Add(form);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Form/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var form = await _context.Forms
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Pnr == id.Value);

            if (form == null)
            {
                return NotFound();
            }

            return View(form);
        }
    }
}
