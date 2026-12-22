using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using System.Security.Claims;

namespace SafeCampus.Controllers;

/// <summary>Halaman notifikasi lengkap untuk semua aktor.</summary>
[Authorize]
public class NotifikasiController : Controller
{
    private readonly ApplicationDbContext _db;

    public NotifikasiController(ApplicationDbContext db) => _db = db;

    private int AmbilIdUser()
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var idUser = AmbilIdUser();

        ViewBag.NotifikasiList = await _db.Notifikasi
            .AsNoTracking()
            .Where(n => n.IdUser == idUser)
            .OrderByDescending(n => n.TanggalNotifikasi)
            .Take(100)
            .ToListAsync();

        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TandaiSemuaDibaca()
    {
        var idUser = AmbilIdUser();
        var belumDibaca = await _db.Notifikasi
            .Where(n => n.IdUser == idUser && !n.SudahDibaca)
            .ToListAsync();

        foreach (var n in belumDibaca)
            n.SudahDibaca = true;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
