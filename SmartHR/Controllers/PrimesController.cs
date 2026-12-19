
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;
using SmartHR.Data;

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
    public async Task<IActionResult> Details(int? idprime)
    {
        if (idprime == null)
        {
            return NotFound();
        }

        var prime = await _context.Primes
            .FirstOrDefaultAsync(m => m.IdPrime == idprime);
        if (prime == null)
        {
            return NotFound();
        }

        return View(prime);
    }

    // GET: PRIMES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRIMES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdPrime,Libelle,Montant,DateAttribution,Description,IdEmploye,Employe")] Prime prime)
    {
        if (ModelState.IsValid)
        {
            _context.Add(prime);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(prime);
    }

    // GET: PRIMES/Edit/5
    public async Task<IActionResult> Edit(int? idprime)
    {
        if (idprime == null)
        {
            return NotFound();
        }

        var prime = await _context.Primes.FindAsync(idprime);
        if (prime == null)
        {
            return NotFound();
        }
        return View(prime);
    }

    // POST: PRIMES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idprime, [Bind("IdPrime,Libelle,Montant,DateAttribution,Description,IdEmploye,Employe")] Prime prime)
    {
        if (idprime != prime.IdPrime)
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
        return View(prime);
    }

    // GET: PRIMES/Delete/5
    public async Task<IActionResult> Delete(int? idprime)
    {
        if (idprime == null)
        {
            return NotFound();
        }

        var prime = await _context.Primes
            .FirstOrDefaultAsync(m => m.IdPrime == idprime);
        if (prime == null)
        {
            return NotFound();
        }

        return View(prime);
    }

    // POST: PRIMES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idprime)
    {
        var prime = await _context.Primes.FindAsync(idprime);
        if (prime != null)
        {
            _context.Primes.Remove(prime);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PrimeExists(int? idprime)
    {
        return _context.Primes.Any(e => e.IdPrime == idprime);
    }
}
