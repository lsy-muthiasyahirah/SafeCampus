using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using System.Security.Claims;

namespace SafeCampus.Controllers;

[Authorize(Roles = "admin")]
public class AdminController : Controller
{
    private const int UkuranHalaman = 8;
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int AmbilIdUser()
    {
        var klaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(klaim, out var id) ? id : 0;
    }

    // ============================================================
    //  DASHBOARD UTAMA (Ringkasan + 5 Pengaduan Terbaru)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var vm = await BangunDashboardVmAsync(status: null, halaman: 1, ukuran: 5);
        return View(vm);
    }

    // ============================================================
    //  DAFTAR SEMUA PENGADUAN (Filter & Pagination)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Pengaduan(StatusLaporan? status, int halaman = 1)
    {
        var vm = await BangunDashboardVmAsync(status, halaman, UkuranHalaman);
        return View(vm);
    }

    // ============================================================
    //  KATEGORI PENGADUAN (Lihat & Tambah Kategori)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Kategori()
    {
        var vm = new AdminKategoriViewModel
        {
            DaftarKategori = await AmbilDaftarKategoriAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TambahKategori(AdminKategoriViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.DaftarKategori = await AmbilDaftarKategoriAsync();
            return View("Kategori", vm);
        }

        var nama = vm.NamaKategoriBaru.Trim();
        bool sudahAda = await _db.Kategori.AnyAsync(k => k.NamaKategori.ToLower() == nama.ToLower());
        if (sudahAda)
        {
            ModelState.AddModelError(nameof(vm.NamaKategoriBaru), "Kategori dengan nama tersebut sudah ada.");
            vm.DaftarKategori = await AmbilDaftarKategoriAsync();
            return View("Kategori", vm);
        }

        _db.Kategori.Add(new Kategori
        {
            NamaKategori = nama,
            Deskripsi    = string.IsNullOrWhiteSpace(vm.DeskripsiBaru) ? null : vm.DeskripsiBaru.Trim()
        });
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Kategori \"{nama}\" berhasil ditambahkan.";
        return RedirectToAction(nameof(Kategori));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HapusKategori(int id)
    {
        var kategori = await _db.Kategori
            .Include(k => k.Pengaduan)
            .FirstOrDefaultAsync(k => k.IdKategori == id);

        if (kategori is null) return NotFound();

        if (kategori.Pengaduan.Any())
        {
            TempData["Error"] = $"Kategori \"{kategori.NamaKategori}\" tidak dapat dihapus karena masih digunakan oleh {kategori.Pengaduan.Count} pengaduan.";
            return RedirectToAction(nameof(Kategori));
        }

        _db.Kategori.Remove(kategori);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Kategori \"{kategori.NamaKategori}\" berhasil dihapus.";
        return RedirectToAction(nameof(Kategori));
    }

    // ============================================================
    //  TINDAK LANJUT (Laporan yang perlu divalidasi / diproses)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> TindakLanjut(StatusLaporan? status)
    {
        var query = _db.Pengaduan
            .AsNoTracking()
            .Where(p => p.Status == StatusLaporan.MenungguValidasi
                     || p.Status == StatusLaporan.Valid
                     || p.Status == StatusLaporan.ButuhInformasi
                     || p.Status == StatusLaporan.Diproses);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var items = await query
            .OrderByDescending(p => p.TanggalPengaduan)
            .Select(p => new AdminDashboardItem
            {
                IdPengaduan      = p.IdPengaduan,
                NamaPelapor      = p.Pelapor != null ? p.Pelapor.Nama : "-",
                NamaKategori     = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian   = p.LokasiKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                Status           = p.Status,
                JumlahTanggapan  = p.DaftarTanggapan.Count
            })
            .ToListAsync();

        var vm = await BangunStatistikAsync();
        vm.Items        = items;
        vm.FilterStatus = status;
        vm.TotalData    = items.Count;

        return View(vm);
    }

    // ============================================================
    //  PENDAMPINGAN (Komunikasi & Tanggapan terhadap Laporan)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Pendampingan()
    {
        var items = await _db.Pengaduan
            .AsNoTracking()
            .Where(p => p.Status != StatusLaporan.Ditolak)
            .OrderByDescending(p => p.TanggalPengaduan)
            .Select(p => new AdminDashboardItem
            {
                IdPengaduan      = p.IdPengaduan,
                NamaPelapor      = p.Pelapor != null ? p.Pelapor.Nama : "-",
                NamaKategori     = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian   = p.LokasiKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                Status           = p.Status,
                JumlahTanggapan  = p.DaftarTanggapan.Count
            })
            .ToListAsync();

        var vm = await BangunStatistikAsync();
        vm.Items     = items;
        vm.TotalData = items.Count;

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Rujukan()
    {
        var daftarRujukan = await _db.Rujukan
            .Include(r => r.Pengaduan)
                .ThenInclude(p => p!.Pelapor)
            .Include(r => r.Admin)
            .OrderByDescending(r => r.TanggalRujukan)
            .ToListAsync();

        return View(daftarRujukan);
    }

    [HttpGet]
    public async Task<IActionResult> TambahRujukan(int idPengaduan)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.Pelapor)
            .Include(p => p.Kategori)
            .FirstOrDefaultAsync(p => p.IdPengaduan == idPengaduan);

        if (pengaduan == null)
        {
            return NotFound();
        }

        var vm = new RujukanViewModel
        {
            IdPengaduan = pengaduan.IdPengaduan,
            NamaPelapor = pengaduan.Pelapor?.Nama,
            NamaKategori = pengaduan.Kategori?.NamaKategori,
            TanggalRujukan = DateTime.Today
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> TambahPendampingan(int idPengaduan)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.Pelapor)
            .Include(p => p.Kategori)
            .FirstOrDefaultAsync(p => p.IdPengaduan == idPengaduan);

        if (pengaduan == null)
        {
            return NotFound();
        }

        var vm = new CatatanPendampinganViewModel
        {
            IdPengaduan = pengaduan.IdPengaduan,
            NamaPelapor = pengaduan.Pelapor?.Nama,
            NamaKategori = pengaduan.Kategori?.NamaKategori,
            TanggalPendampingan = DateTime.Today
        };

        return View(vm);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TambahPendampingan(
        CatatanPendampinganViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.Pelapor)
            .Include(p => p.Kategori)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            vm.NamaPelapor = pengaduan.Pelapor?.Nama;
            vm.NamaKategori = pengaduan.Kategori?.NamaKategori;

            return View(vm);
        }

        int idAdmin = AmbilIdUser();

        if (idAdmin <= 0)
        {
            return Forbid();
        }

        var catatan = new CatatanPendampingan
        {
            IdPengaduan = vm.IdPengaduan,
            IdAdmin = idAdmin,
            JenisPendampingan = vm.JenisPendampingan.Trim(),
            Deskripsi = vm.Deskripsi.Trim(),
            Hasil = vm.Hasil.Trim(),
            TanggalPendampingan = vm.TanggalPendampingan
        };

        _db.CatatanPendampingan.Add(catatan);
        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan = $"Admin menambahkan catatan pendampingan pada pengaduan #{pengaduan.IdPengaduan}.",
            TanggalNotifikasi = DateTime.Now
        });
        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Catatan pendampingan berhasil disimpan.";

        return RedirectToAction(nameof(Pendampingan));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TambahRujukan(RujukanViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.Pelapor)
            .Include(p => p.Kategori)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan == null)
        {
            return NotFound();
        }

        // Jika validasi gagal, tampilkan kembali informasi pengaduan.
        if (!ModelState.IsValid)
        {
            vm.NamaPelapor = pengaduan.Pelapor?.Nama;
            vm.NamaKategori = pengaduan.Kategori?.NamaKategori;

            return View(vm);
        }

        int idAdmin = AmbilIdUser();

        if (idAdmin <= 0)
        {
            return Forbid();
        }

        var rujukan = new Rujukan
        {
            IdPengaduan = vm.IdPengaduan,
            IdAdmin = idAdmin,
            NamaInstansi = vm.NamaInstansi.Trim(),
            JenisLayanan = vm.JenisLayanan?.Trim() ?? string.Empty,
            Alasan = vm.Alasan.Trim(),
            TanggalRujukan = vm.TanggalRujukan,
            Keterangan = vm.Keterangan?.Trim()
        };

        _db.Rujukan.Add(rujukan);
        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan = $"Admin menambahkan rujukan pada pengaduan #{pengaduan.IdPengaduan}.",
            TanggalNotifikasi = DateTime.Now
        });
        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Data rujukan berhasil disimpan.";

        return RedirectToAction(nameof(Rujukan));
    }


    // ============================================================
    //  DETAIL PENGADUAN (Redirect ke PengaduanController.Detail)
    // ============================================================

    [HttpGet]
    public IActionResult Detail(int id)
        => RedirectToAction("Detail", "Pengaduan", new { id });

    // ============================================================
    //  HELPERS
    // ============================================================

    private async Task<AdminDashboardViewModel> BangunDashboardVmAsync(StatusLaporan? status, int halaman, int ukuran)
    {
        var query = _db.Pengaduan.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var total        = await query.CountAsync();
        var totalHalaman = Math.Max(1, (int)Math.Ceiling(total / (double)ukuran));
        halaman          = Math.Clamp(halaman, 1, totalHalaman);

        var items = await query
            .OrderByDescending(p => p.TanggalPengaduan)
            .Skip((halaman - 1) * ukuran)
            .Take(ukuran)
            .Select(p => new AdminDashboardItem
            {
                IdPengaduan      = p.IdPengaduan,
                NamaPelapor      = p.Pelapor != null ? p.Pelapor.Nama : "-",
                NamaKategori     = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian   = p.LokasiKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                Status           = p.Status,
                JumlahTanggapan  = p.DaftarTanggapan.Count
            })
            .ToListAsync();

        var vm = await BangunStatistikAsync();
        vm.Items        = items;
        vm.FilterStatus = status;
        vm.Halaman      = halaman;
        vm.TotalHalaman = totalHalaman;
        vm.TotalData    = total;

        return vm;
    }

    private async Task<AdminDashboardViewModel> BangunStatistikAsync()
    {
        var semua = _db.Pengaduan.AsNoTracking();
        return new AdminDashboardViewModel
        {
            JumlahTotal    = await semua.CountAsync(),
            JumlahMenunggu = await semua.CountAsync(p => p.Status == StatusLaporan.MenungguValidasi),
            JumlahDiproses = await semua.CountAsync(p => p.Status == StatusLaporan.Diproses || p.Status == StatusLaporan.Valid || p.Status == StatusLaporan.ButuhInformasi),
            JumlahSelesai  = await semua.CountAsync(p => p.Status == StatusLaporan.Selesai)
        };
    }

    private Task<List<AdminKategoriItem>> AmbilDaftarKategoriAsync()
        => _db.Kategori
            .AsNoTracking()
            .OrderBy(k => k.NamaKategori)
            .Select(k => new AdminKategoriItem
            {
                IdKategori      = k.IdKategori,
                NamaKategori    = k.NamaKategori,
                Deskripsi       = k.Deskripsi,
                JumlahPengaduan = k.Pengaduan.Count
            })
            .ToListAsync();
}
