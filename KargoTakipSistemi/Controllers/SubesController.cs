
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KargoTakipSistemi.Models;

public class SubesController : Controller
{
    private readonly UygulamaDbContext _context;

    public SubesController(UygulamaDbContext context)
    {
        _context = context;
    }

    // GET: SUBES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Subeler.ToListAsync());
    }

    // GET: SUBES/Details/5
    public async Task<IActionResult> Details(int? subeid)
    {
        if (subeid == null)
        {
            return NotFound();
        }

        var sube = await _context.Subeler
            .FirstOrDefaultAsync(m => m.SubeId == subeid);
        if (sube == null)
        {
            return NotFound();
        }

        return View(sube);
    }

    // GET: SUBES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SUBES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SubeId,SubeAdi,Sehir,Adres,Kargolar")] Sube sube)
    {
        if (ModelState.IsValid)
        {
            _context.Add(sube);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(sube);
    }

    // GET: SUBES/Edit/5
    public async Task<IActionResult> Edit(int? subeid)
    {
        if (subeid == null)
        {
            return NotFound();
        }

        var sube = await _context.Subeler.FindAsync(subeid);
        if (sube == null)
        {
            return NotFound();
        }
        return View(sube);
    }

    // POST: SUBES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? subeid, [Bind("SubeId,SubeAdi,Sehir,Adres,Kargolar")] Sube sube)
    {
        if (subeid != sube.SubeId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(sube);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SubeExists(sube.SubeId))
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
        return View(sube);
    }

    // GET: SUBES/Delete/5
    public async Task<IActionResult> Delete(int? subeid)
    {
        if (subeid == null)
        {
            return NotFound();
        }

        var sube = await _context.Subeler
            .FirstOrDefaultAsync(m => m.SubeId == subeid);
        if (sube == null)
        {
            return NotFound();
        }

        return View(sube);
    }

    // POST: SUBES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? subeid)
    {
        var sube = await _context.Subeler.FindAsync(subeid);
        if (sube != null)
        {
            _context.Subeler.Remove(sube);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SubeExists(int? subeid)
    {
        return _context.Subeler.Any(e => e.SubeId == subeid);
    }
}
