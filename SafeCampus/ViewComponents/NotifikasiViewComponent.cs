using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using System.Security.Claims;

namespace SafeCampus.ViewComponents;

public class NotifikasiViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;

    public NotifikasiViewComponent(ApplicationDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var idUser = int.TryParse(
            HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        var notifikasi = await _db.Notifikasi
            .AsNoTracking()
            .Where(n => n.IdUser == idUser && !n.SudahDibaca)
            .OrderByDescending(n => n.TanggalNotifikasi)
            .ToListAsync();

        return View(notifikasi);
    }
}
