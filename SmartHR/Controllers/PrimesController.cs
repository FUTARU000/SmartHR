
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;
using SmartHR.Helpers;

public class PrimesController : Controller
{
    private readonly ApplicationDbContext _context;

    public PrimesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PRIMES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Primes.ToListAsync());
    }

    // GET: PRIMES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var prime = await _context.Primes
            .FirstOrDefaultAsync(m => m.IdPrime == id);
        if (prime == null)
        {
            return NotFound();
        }

        return View(prime);
    }

    // GET: PRIMES/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync(null);
        return View();
    }

    // POST: PRIMES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPrime,Libelle,Montant,DateAttribution,Description,IdEmploye")] Prime prime)
    {
        if (ModelState.IsValid)
        {
            _context.Add(prime);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadLookupsAsync(prime);
        return View(prime);
    }

    // GET: PRIMES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var prime = await _context.Primes.FindAsync(id);
        if (prime == null)
        {
            return NotFound();
        }
        await LoadLookupsAsync(prime);
        return View(prime);
    }

    // POST: PRIMES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("IdPrime,Libelle,Montant,DateAttribution,Description,IdEmploye")] Prime prime)
    {
        if (id != prime.IdPrime)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(prime);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrimeExists(prime.IdPrime))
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
        await LoadLookupsAsync(prime);
        return View(prime);
    }

    // GET: PRIMES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var prime = await _context.Primes
            .FirstOrDefaultAsync(m => m.IdPrime == id);
        if (prime == null)
        {
            return NotFound();
        }

        return View(prime);
    }

    // POST: PRIMES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var prime = await _context.Primes.FindAsync(id);
        if (prime != null)
        {
            _context.Primes.Remove(prime);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Fills the dropdown lists used by the Create/Edit forms.
    private async Task LoadLookupsAsync(Prime? prime)
    {
        ViewData["IdEmploye"] = await LookupLists.EmployesAsync(_context, prime?.IdEmploye);
    }

    private bool PrimeExists(int? id)
    {
        return _context.Primes.Any(e => e.IdPrime == id);
    }
}
