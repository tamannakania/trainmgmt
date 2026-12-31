using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using trainmgmt.Models;

public class TrainDatumsController : Controller
{
    private readonly TrainManagementContext _context;

    public TrainDatumsController(TrainManagementContext context)
    {
        _context = context;
    }

    // GET: TrainDatums
    // Display all trains
    public async Task<IActionResult> Index()
    {
        return View(await _context.TrainData.ToListAsync());
    }

    // GET: TrainDatums/Details/5
    // Display individual train details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var traindatum = await _context.TrainData
            .FirstOrDefaultAsync(m => m.TrainNum == id);

        if (traindatum == null)
        {
            return NotFound();
        }

        return View(traindatum);
    }

    // GET: TrainDatums/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TrainDatums/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("TrainNum,TrainName,TrainType,Seats")]
        TrainDatum traindatum)
    {
        if (ModelState.IsValid)
        {
            _context.Add(traindatum);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(traindatum);
    }

    // GET: TrainDatums/Edit/5
    // Retrieve train details for editing
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var traindatum = await _context.TrainData.FindAsync(id);

        if (traindatum == null)
        {
            return NotFound();
        }

        return View(traindatum);
    }

    // POST: TrainDatums/Edit/5
    // Save updated train details
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("TrainNum,TrainName,TrainType,Seats")]
        TrainDatum traindatum)
    {
        if (id != traindatum.TrainNum)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(traindatum);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TrainDatumExists(traindatum.TrainNum))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        return View(traindatum);
    }

    // GET: TrainDatums/Delete/5
    // Show delete confirmation
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var traindatum = await _context.TrainData
            .FirstOrDefaultAsync(m => m.TrainNum == id);

        if (traindatum == null)
        {
            return NotFound();
        }

        return View(traindatum);
    }

    // POST: TrainDatums/Delete/5
    // Delete selected train
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var traindatum = await _context.TrainData.FindAsync(id);

        if (traindatum != null)
        {
            _context.TrainData.Remove(traindatum);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // Check whether train exists
    private bool TrainDatumExists(int id)
    {
        return _context.TrainData.Any(e => e.TrainNum == id);
    }
}
