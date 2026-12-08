
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;

namespace SafeCampus.Controllers
{
    [Authorize(Roles = "admin")]
    public class KategoriController : Controller
    {
        private readonly ApplicationDbContext _db;

        public KategoriController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Menampilkan daftar kategori
        public async Task<IActionResult> Index()
        {
            var kategori = await _db.Kategori
                .AsNoTracking()
                .OrderBy(k => k.IdKategori)
                .ToListAsync();

            return View(kategori);
        }


        // Menampilkan halaman tambah kategori
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Menyimpan kategori baru ke database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("NamaKategori,Deskripsi")] Kategori kategori)
        {
            if (!ModelState.IsValid)
            {
                return View(kategori);
            }

            bool sudahAda = await _db.Kategori
                .AnyAsync(k => k.NamaKategori == kategori.NamaKategori);

            if (sudahAda)
            {
                ModelState.AddModelError(
                    "NamaKategori",
                    "Kategori tersebut sudah tersedia."
                );

                return View(kategori);
            }

            _db.Kategori.Add(kategori);
            await _db.SaveChangesAsync();

            TempData["Pesan"] = "Kategori berhasil ditambahkan.";

            return RedirectToAction(nameof(Index));
        }

        // Menampilkan halaman edit kategori
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var kategori = await _db.Kategori.FindAsync(id);

            if (kategori == null)
            {
                return NotFound();
            }

            return View(kategori);
        }

        // Menyimpan perubahan kategori
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdKategori,NamaKategori,Deskripsi")] Kategori input)
        {
            if (id != input.IdKategori)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            bool namaSudahAda = await _db.Kategori.AnyAsync(k =>
                k.IdKategori != id &&
                k.NamaKategori == input.NamaKategori);

            if (namaSudahAda)
            {
                ModelState.AddModelError(
                    "NamaKategori",
                    "Nama kategori tersebut sudah digunakan."
                );

                return View(input);
            }

            var kategori = await _db.Kategori.FindAsync(id);

            if (kategori == null)
            {
                return NotFound();
            }

            kategori.NamaKategori = input.NamaKategori;
            kategori.Deskripsi = input.Deskripsi;

            await _db.SaveChangesAsync();

            TempData["Pesan"] = "Kategori berhasil diperbarui.";

            return RedirectToAction(nameof(Index));
        }


        // Menampilkan halaman konfirmasi hapus kategori
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var kategori = await _db.Kategori
                .Include(k => k.Pengaduan)
                .FirstOrDefaultAsync(k => k.IdKategori == id);

            if (kategori == null)
            {
                return NotFound();
            }

            ViewBag.SedangDigunakan = kategori.Pengaduan.Any();

            return View(kategori);
        }

        // Memproses penghapusan kategori
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kategori = await _db.Kategori
                .Include(k => k.Pengaduan)
                .FirstOrDefaultAsync(k => k.IdKategori == id);

            if (kategori == null)
            {
                return NotFound();
            }

            // Cegah penghapusan jika kategori sudah digunakan
            if (kategori.Pengaduan.Any())
            {
                TempData["Pesan"] =
                    "Kategori tidak dapat dihapus karena sudah digunakan dalam laporan.";

                return RedirectToAction(nameof(Index));
            }

            _db.Kategori.Remove(kategori);
            await _db.SaveChangesAsync();

            TempData["Pesan"] = "Kategori berhasil dihapus.";

            return RedirectToAction(nameof(Index));
        }


    }
}
