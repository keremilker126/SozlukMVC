using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SozlukMVC.Data;
using SozlukMVC.Models;

namespace SozlukMVC.Controllers;

public class KelimeController : Controller
{
    private readonly ILogger<KelimeController> _logger;
    private readonly ApplicationDbContext _context;
    public KelimeController(ILogger<KelimeController> logger, ApplicationDbContext context)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<IActionResult> Index()
    {
        var Kelimeler = await _context.Kelimeler.ToListAsync();
        return View(Kelimeler);
    }
    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Ekle(Kelime kelime)
    {
        if (kelime == null)
        {
            return NotFound();
        }
        await _context.Kelimeler.AddAsync(kelime);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Sil(int id)
    {
        var silinecek = await _context.Kelimeler.FindAsync(id);
        if (silinecek == null)
        {
            return NotFound();
        }
        _context.Kelimeler.Remove(silinecek);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var kelime = await _context.Kelimeler.FindAsync(id);
        if (kelime == null)
        {
            return NotFound();
        }
        return View(kelime);
    }
    [HttpPost]
    public async Task<IActionResult> Duzenle(Kelime kelime)
    {
        
        if (kelime == null)
        {
            return NotFound();
        }
        _context.Kelimeler.Update(kelime);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }




}
