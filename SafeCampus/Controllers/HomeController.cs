using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using System.Diagnostics;
using System.Security.Claims;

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
        if (User.Identity?.IsAuthenticated == true)
        {
            var role = (User.FindFirstValue(ClaimTypes.Role) ?? string.Empty).ToLowerInvariant();
            return role switch
            {
                RolePengguna.Verifikator => RedirectToAction("Index", "Verifikator"),
                RolePengguna.Kemahasiswaan => RedirectToAction("Index", "Kemahasiswaan"),
                _ => RedirectToAction("Dashboard", "Pengaduan")
            };
        }

        var vm = new LandingPageViewModel
        {
            DaftarKategori = await _db.Kategori
                .AsNoTracking()
                .OrderBy(k => k.IdKategori)
                .ToListAsync(),
            TotalLaporan = await _db.Pengaduan.AsNoTracking().CountAsync(),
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