
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KargoTakipSistemi.Models;

public class KargoesController : Controller
{
    private readonly UygulamaDbContext _context;

    public KargoesController(UygulamaDbContext context)
    {
        _context = context;
    }

    // GET: KARGOS
    public async Task<IActionResult> Index()
    {
        // Include komutu ile Kargoları çekerken, ilişkili olduğu Şube bilgilerini de peşine takıp getiriyoruz.
        var uygulamaDbContext = _context.Kargolar.Include(k => k.Sube);

        return View(await uygulamaDbContext.ToListAsync());
    }

    // GET: KARGOS/Details/5
    public async Task<IActionResult> Details(int? kargoid)
    {
        if (kargoid == null)
        {
            return NotFound();
        }

        var kargo = await _context.Kargolar
            .FirstOrDefaultAsync(m => m.KargoId == kargoid);
        if (kargo == null)
        {
            return NotFound();
        }

        return View(kargo);
    }

    // GET: KARGOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KARGOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("KargoId,TakipNumarasi,Gonderici,Alici,SubeId,Sube,DurumKayitlari")] Kargo kargo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(kargo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(kargo);
    }

    // GET: KARGOS/Edit/5
    public async Task<IActionResult> Edit(int? kargoid)
    {
        if (kargoid == null)
        {
            return NotFound();
        }

        var kargo = await _context.Kargolar.FindAsync(kargoid);
        if (kargo == null)
        {
            return NotFound();
        }
        return View(kargo);
    }

    // POST: KARGOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? kargoid, [Bind("KargoId,TakipNumarasi,Gonderici,Alici,SubeId,Sube,DurumKayitlari")] Kargo kargo)
    {
        if (kargoid != kargo.KargoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(kargo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KargoExists(kargo.KargoId))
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
        return View(kargo);
    }

    // GET: KARGOS/Delete/5
    public async Task<IActionResult> Delete(int? kargoid)
    {
        if (kargoid == null)
        {
            return NotFound();
        }

        var kargo = await _context.Kargolar
            .FirstOrDefaultAsync(m => m.KargoId == kargoid);
        if (kargo == null)
        {
            return NotFound();
        }

        return View(kargo);
    }

    // POST: KARGOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? kargoid)
    {
        var kargo = await _context.Kargolar.FindAsync(kargoid);
        if (kargo != null)
        {
            _context.Kargolar.Remove(kargo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KargoExists(int? kargoid)
    {
        return _context.Kargolar.Any(e => e.KargoId == kargoid);
    }
}
