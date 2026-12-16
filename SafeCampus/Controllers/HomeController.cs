using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using System.Diagnostics;

namespace SafeCampus.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Kalau sudah login, arahkan sesuai role
        if (User.Identity?.IsAuthenticated == true)
        {
            return User.IsInRole("admin")
                ? RedirectToAction("Index",   "Admin")
                : RedirectToAction("Dashboard", "Pengaduan");
        }

        // Tampilkan Landing Page untuk pengunjung yang belum login
        var vm = new LandingPageViewModel
        {
            DaftarKategori = await _db.Kategori
                .AsNoTracking()
                .OrderBy(k => k.IdKategori)
                .ToListAsync(),
            TotalLaporan   = await _db.Pengaduan.AsNoTracking().CountAsync(),
            LaporanSelesai = await _db.Pengaduan.AsNoTracking()
                .CountAsync(p => p.Status == StatusLaporan.Selesai)
        };

        return View(vm);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
