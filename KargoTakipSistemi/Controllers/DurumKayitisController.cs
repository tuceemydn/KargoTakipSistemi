
using KargoTakipSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class DurumKayitisController : Controller
{
    private readonly UygulamaDbContext _context;

    public DurumKayitisController(UygulamaDbContext context)
    {
        _context = context;
    }

    // GET: DURUMKAYITIS
    public async Task<IActionResult> Index()
    {
        // Include ile kargo bilgilerini de çekiyoruz
        var uygulamaDbContext = _context.DurumKayitlari.Include(d => d.Kargo);
        return View(await uygulamaDbContext.ToListAsync());
    }

    // GET: DURUMKAYITIS/Details/5
    public async Task<IActionResult> Details(int? kayitid)
    {
        if (kayitid == null)
        {
            return NotFound();
        }

        var durumkayiti = await _context.DurumKayitlari
            .FirstOrDefaultAsync(m => m.KayitId == kayitid);
        if (durumkayiti == null)
        {
            return NotFound();
        }

        return View(durumkayiti);
    }

    // GET: DURUMKAYITIS/Create
    // GET: DURUMKAYITIS/Create
    public IActionResult Create()
    {
        // Kargo listesini View'a gönderiyoruz, ekranda Takip Numarası görünecek
        ViewData["KargoId"] = new SelectList(_context.Kargolar, "KargoId", "TakipNumarasi");
        return View();
    }

    // POST: DURUMKAYITIS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("KayitId,Tarih,DurumAciklamasi,KargoId,Kargo")] DurumKayiti durumkayiti)
    {
        if (ModelState.IsValid)
        {
            _context.Add(durumkayiti);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["KargoId"] = new SelectList(_context.Kargolar, "KargoId", "TakipNumarasi", durumkayiti.KargoId);
        return View(durumkayiti);
    }

    // GET: DURUMKAYITIS/Edit/5
    public async Task<IActionResult> Edit(int? kayitid)
    {
        if (kayitid == null)
        {
            return NotFound();
        }

        var durumkayiti = await _context.DurumKayitlari.FindAsync(kayitid);
        if (durumkayiti == null)
        {
            return NotFound();
        }
        return View(durumkayiti);
    }

    // POST: DURUMKAYITIS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? kayitid, [Bind("KayitId,Tarih,DurumAciklamasi,KargoId,Kargo")] DurumKayiti durumkayiti)
    {
        if (kayitid != durumkayiti.KayitId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(durumkayiti);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DurumKayitiExists(durumkayiti.KayitId))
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
        return View(durumkayiti);
    }

    // GET: DURUMKAYITIS/Delete/5
    public async Task<IActionResult> Delete(int? kayitid)
    {
        if (kayitid == null)
        {
            return NotFound();
        }

        var durumkayiti = await _context.DurumKayitlari
            .FirstOrDefaultAsync(m => m.KayitId == kayitid);
        if (durumkayiti == null)
        {
            return NotFound();
        }

        return View(durumkayiti);
    }

    // POST: DURUMKAYITIS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? kayitid)
    {
        var durumkayiti = await _context.DurumKayitlari.FindAsync(kayitid);
        if (durumkayiti != null)
        {
            _context.DurumKayitlari.Remove(durumkayiti);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DurumKayitiExists(int? kayitid)
    {
        return _context.DurumKayitlari.Any(e => e.KayitId == kayitid);
    }
}
