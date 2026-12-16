using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using SafeCampus.Services;
using System.Security.Claims;

namespace SafeCampus.Controllers;

[Authorize]
public class PengaduanController : Controller
{
    private const int UkuranHalaman = 8;

    private readonly ApplicationDbContext  _db;
    private readonly IFileUploadService    _upload;
    private readonly IWebHostEnvironment   _env;
    private readonly ILogger<PengaduanController> _logger;

    public PengaduanController(
        ApplicationDbContext db,
        IFileUploadService upload,
        IWebHostEnvironment env,
        ILogger<PengaduanController> logger)
    {
        _db     = db;
        _upload = upload;
        _env    = env;
        _logger = logger;
    }

    // Ambil IdUser dari claim cookie
    private int AmbilIdUser()
    {
        var klaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(klaim, out var id) ? id : 0;
    }

    private bool IsAdmin => User.IsInRole("admin");

    [HttpGet]
    public async Task<IActionResult> Dashboard(string? tab = "semua", int? selectedId = null)
    {
        if (IsAdmin)
            return RedirectToAction("Index", "Admin");

        var idUser = AmbilIdUser();
        var semua = await _db.Pengaduan
            .AsNoTracking()
            .Where(p => p.IdPelapor == idUser)
            .Include(p => p.Kategori)
            .Include(p => p.DaftarBukti)
            .OrderByDescending(p => p.TanggalPengaduan)
            .ToListAsync();

        var seluruhLaporan = semua.Select(p => new DashboardLaporanItem
        {
            IdPengaduan = p.IdPengaduan,
            NamaKategori = p.Kategori?.NamaKategori ?? "-",
            LokasiKejadian = p.LokasiKejadian,
            TanggalKejadian = p.TanggalKejadian,
            TanggalPengaduan = p.TanggalPengaduan,
            Deskripsi = p.Deskripsi,
            Status = p.Status,
            Bukti = p.DaftarBukti.Select(b => new DashboardBuktiItem
            {
                IdBukti = b.IdBukti,
                NamaFile = b.NamaFile
            }).ToList()
        }).ToList();

        tab = tab?.ToLowerInvariant() switch
        {
            "validasi" or "proses" or "selesai" => tab.ToLowerInvariant(),
            _ => "semua"
        };

        var laporanTerfilter = tab switch
        {
            "validasi" => seluruhLaporan.Where(p => p.Status == StatusLaporan.MenungguValidasi).ToList(),
            "proses" => seluruhLaporan.Where(p => p.Status is StatusLaporan.Valid or StatusLaporan.ButuhInformasi or StatusLaporan.Diproses).ToList(),
            "selesai" => seluruhLaporan.Where(p => p.Status is StatusLaporan.Selesai or StatusLaporan.Ditolak).ToList(),
            _ => seluruhLaporan
        };

        var laporanTerpilih = laporanTerfilter.FirstOrDefault(p => p.IdPengaduan == selectedId)
            ?? laporanTerfilter.FirstOrDefault();

        var vm = new MahasiswaDashboardViewModel
        {
            JumlahTotal = seluruhLaporan.Count,
            JumlahValidasi = seluruhLaporan.Count(p => p.Status == StatusLaporan.MenungguValidasi),
            JumlahProses = seluruhLaporan.Count(p => p.Status is StatusLaporan.Valid or StatusLaporan.ButuhInformasi or StatusLaporan.Diproses),
            JumlahSelesai = seluruhLaporan.Count(p => p.Status is StatusLaporan.Selesai or StatusLaporan.Ditolak),
            TabAktif = tab,
            Laporan = laporanTerfilter,
            LaporanTerpilih = laporanTerpilih
        };

        ViewBag.NotifikasiBelumDibaca = await _db.Notifikasi.AsNoTracking()
            .CountAsync(n => n.IdUser == idUser && !n.SudahDibaca);

        return View(vm);
    }

    // ============================================================
    //  INDEX — Arahkan ke Dashboard Admin baru / Riwayat Mahasiswa
    // ============================================================

    [HttpGet]
    public IActionResult Index(StatusLaporan? status, int halaman = 1)
    {
        if (!IsAdmin)
            return RedirectToAction(nameof(Dashboard));

        if (status.HasValue || halaman > 1)
            return RedirectToAction("Pengaduan", "Admin", new { status, halaman });

        return RedirectToAction("Index", "Admin");
    }

    // ============================================================
    //  RIWAYAT — daftar pengaduan milik mahasiswa yang login
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Riwayat(string? tab = null, StatusLaporan? status = null, int halaman = 1)
    {
        var idUser = AmbilIdUser();

        // Admin dialihkan ke Daftar Pengaduan Admin
        if (IsAdmin)
            return RedirectToAction("Pengaduan", "Admin");

        tab ??= status switch
        {
            StatusLaporan.MenungguValidasi => "validasi",
            StatusLaporan.Valid or StatusLaporan.ButuhInformasi or StatusLaporan.Diproses => "proses",
            StatusLaporan.Selesai or StatusLaporan.Ditolak => "selesai",
            _ => "semua"
        };
        tab = tab.ToLowerInvariant() is "validasi" or "proses" or "selesai" ? tab.ToLowerInvariant() : "semua";

        var query = _db.Pengaduan
            .AsNoTracking()
            .Where(p => p.IdPelapor == idUser);

        ViewBag.JumlahSemua = await query.CountAsync();
        ViewBag.JumlahValidasi = await query.CountAsync(p => p.Status == StatusLaporan.MenungguValidasi);
        ViewBag.JumlahProses = await query.CountAsync(p => p.Status == StatusLaporan.Valid || p.Status == StatusLaporan.ButuhInformasi || p.Status == StatusLaporan.Diproses);
        ViewBag.JumlahSelesai = await query.CountAsync(p => p.Status == StatusLaporan.Selesai || p.Status == StatusLaporan.Ditolak);

        query = tab switch
        {
            "validasi" => query.Where(p => p.Status == StatusLaporan.MenungguValidasi),
            "proses" => query.Where(p => p.Status == StatusLaporan.Valid || p.Status == StatusLaporan.ButuhInformasi || p.Status == StatusLaporan.Diproses),
            "selesai" => query.Where(p => p.Status == StatusLaporan.Selesai || p.Status == StatusLaporan.Ditolak),
            _ => query
        };

        var total        = await query.CountAsync();
        var totalHalaman = Math.Max(1, (int)Math.Ceiling(total / (double)UkuranHalaman));
        halaman          = Math.Clamp(halaman, 1, totalHalaman);

        var items = await query
            .OrderByDescending(p => p.TanggalPengaduan)
            .Skip((halaman - 1) * UkuranHalaman)
            .Take(UkuranHalaman)
            .Select(p => new RiwayatItem
            {
                IdPengaduan      = p.IdPengaduan,
                NamaKategori     = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian   = p.LokasiKejadian,
                TanggalKejadian  = p.TanggalKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                Status           = p.Status,
                JumlahBukti      = p.DaftarBukti.Count
            })
            .ToListAsync();

        return View(new RiwayatPengaduanViewModel
        {
            Items        = items,
            FilterTab    = tab,
            Halaman      = halaman,
            TotalHalaman = totalHalaman,
            TotalData    = total
        });
    }

    // ============================================================
    //  BUAT PENGADUAN
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Buat()
    {
        if (IsAdmin)
            return RedirectToAction("Index", "Admin");

        var vm = new BuatPengaduanViewModel();
        await IsiDataTampilan(vm, AmbilIdUser());
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(30_000_000)]
    public async Task<IActionResult> Buat(BuatPengaduanViewModel vm)
    {
        if (IsAdmin)
            return RedirectToAction("Index", "Admin");

        var idUser = AmbilIdUser();
        var files  = vm.Bukti?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>();

        foreach (var pesan in await _upload.ValidasiAsync(files))
            ModelState.AddModelError(nameof(BuatPengaduanViewModel.Bukti), pesan);

        if (vm.IdKategori is int idKat && !await _db.Kategori.AnyAsync(k => k.IdKategori == idKat))
            ModelState.AddModelError(nameof(BuatPengaduanViewModel.IdKategori), "Kategori tidak valid.");

        if (!ModelState.IsValid)
        {
            await IsiDataTampilan(vm, idUser);
            return View(vm);
        }

        List<BuktiPengaduan> bukti = new();
        try
        {
            bukti = await _upload.SimpanAsync(files);

            var pengaduan = new Pengaduan
            {
                IdPelapor        = idUser,
                IdKategori       = vm.IdKategori!.Value,
                NamaKorban       = vm.NamaKorban.Trim(),
                NpmKorban        = vm.NpmKorban.Trim(),
                TanggalKejadian  = vm.TanggalKejadian!.Value.Date,
                TanggalPengaduan = DateTime.Now,
                LokasiKejadian   = vm.LokasiKejadian.Trim(),
                Deskripsi        = vm.Deskripsi.Trim(),
                DaftarBukti      = bukti
            };

            // Catat riwayat status awal
            pengaduan.DaftarRiwayat.Add(new RiwayatStatus
            {
                StatusSesudahnya = StatusLaporan.MenungguValidasi.ToString(),
                DiubahOleh       = User.FindFirstValue(ClaimTypes.Name) ?? "Sistem",
                Keterangan       = "Pengaduan berhasil dikirim dan menunggu penanganan."
            });

            var adminIds = await _db.Users
                .Where(u => u.Role == "admin")
                .Select(u => u.IdUser)
                .ToListAsync();

            foreach (var adminId in adminIds)
            {
                pengaduan.DaftarNotifikasi.Add(new Notifikasi
                {
                    IdUser = adminId,
                    Pesan = "Pengaduan baru telah dikirim oleh mahasiswa.",
                    TanggalNotifikasi = pengaduan.TanggalPengaduan
                });
            }

            _db.Pengaduan.Add(pengaduan);
            await _db.SaveChangesAsync();

            TempData["PengaduanBaruBerhasil"] = true;
            return RedirectToAction(nameof(Detail), new { id = pengaduan.IdPengaduan });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gagal menyimpan pengaduan");
            _upload.Hapus(bukti.Select(b => b.PathFile));
            ModelState.AddModelError(string.Empty, "Pengaduan gagal disimpan. Silakan coba lagi.");
            await IsiDataTampilan(vm, idUser);
            return View(vm);
        }
    }

    // ============================================================
    //  DETAIL PENGADUAN
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var idUser = AmbilIdUser();

        var pengaduan = await _db.Pengaduan
            .AsNoTracking()
            .Include(p => p.Kategori)
            .Include(p => p.Pelapor)
            .Include(p => p.DaftarBukti)
            .Include(p => p.DaftarTanggapan)
                .ThenInclude(t => t.User)
            .Include(p => p.DaftarRiwayat)
            .Include(p => p.DaftarCatatanTindakLanjut)
                .ThenInclude(c => c.Admin)
            .Include(p => p.DaftarCatatanPendampingan)
                .ThenInclude(c => c.Admin)
            .Include(p => p.DaftarRujukan)
                .ThenInclude(r => r.Admin)
            .FirstOrDefaultAsync(p => p.IdPengaduan == id);

        // NotFound (bukan Forbid) agar orang lain tidak tahu laporan itu ada
        if (pengaduan is null || !pengaduan.BisaDilihatOleh(idUser, IsAdmin))
            return NotFound();

        // Tandai notifikasi terkait laporan ini untuk user ini sebagai sudah dibaca
        var notifBelumDibaca = await _db.Notifikasi
            .Where(n => n.IdPengaduan == id && n.IdUser == idUser && !n.SudahDibaca)
            .ToListAsync();

        if (notifBelumDibaca.Any())
        {
            foreach (var n in notifBelumDibaca)
                n.SudahDibaca = true;
            await _db.SaveChangesAsync();
        }

        return View(pengaduan);
    }

    // ============================================================
    //  UBAH STATUS (admin only)
    // ============================================================

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UbahStatus(int id, StatusLaporan statusBaru, string? keterangan)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == id);

        if (pengaduan is null) return NotFound();

        var statusLama = pengaduan.Status;
        var tanggalPerubahan = DateTime.Now;
        pengaduan.UbahStatus(statusBaru);

        // Catat riwayat perubahan
        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = statusLama.ToString(),
            StatusSesudahnya = statusBaru.ToString(),
            DiubahOleh       = User.FindFirstValue(ClaimTypes.Name) ?? "Admin",
            TanggalPerubahan  = tanggalPerubahan,
            Keterangan       = keterangan
        });

        // Kirim notifikasi ke pelapor
        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser    = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan     = $"Status pengaduan #{pengaduan.IdPengaduan} diubah menjadi: {statusBaru.Label()}",
            TanggalNotifikasi = tanggalPerubahan
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Status pengaduan berhasil diubah menjadi \"{statusBaru.Label()}\".";
        return RedirectToAction(nameof(Detail), new { id });
    }

    // ============================================================
    //  KIRIM TANGGAPAN
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Tanggapan(int id)
    {
        var idUser = AmbilIdUser();
        var pengaduan = await _db.Pengaduan.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPengaduan == id);

        if (pengaduan is null || !pengaduan.BisaDilihatOleh(idUser, IsAdmin))
            return NotFound();

        ViewBag.IdPengaduan = id;
        return View(new KirimTanggapanViewModel { IdPengaduan = id });
    }


    // ============================================================
    //  SIMPAN CATATAN TINDAK LANJUT (admin only)
    // ============================================================

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> SimpanCatatanTindakLanjut(
        int idPengaduan,
        string tindakan,
        string hasil)
    {
        var pengaduan = await _db.Pengaduan
            .FirstOrDefaultAsync(p => p.IdPengaduan == idPengaduan);

        if (pengaduan is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(tindakan) ||
            string.IsNullOrWhiteSpace(hasil))
        {
            TempData["Error"] = "Tindakan dan hasil tindak lanjut wajib diisi.";
            return RedirectToAction(nameof(Detail), new { id = idPengaduan });
        }

        var catatan = new CatatanTindakLanjut
        {
            IdPengaduan = idPengaduan,
            IdAdmin = AmbilIdUser(),
            Tindakan = tindakan.Trim(),
            Hasil = hasil.Trim(),
            TanggalTindakan = DateTime.Now
        };

        _db.CatatanTindakLanjut.Add(catatan);
        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = idPengaduan,
            Pesan = $"Admin menambahkan catatan tindak lanjut pada pengaduan #{idPengaduan}.",
            TanggalNotifikasi = DateTime.Now
        });
        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Catatan tindak lanjut berhasil disimpan.";

        return RedirectToAction(nameof(Detail), new { id = idPengaduan });
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> KirimTanggapan(KirimTanggapanViewModel vm)
    {
        var idUser = AmbilIdUser();
        var pengaduan = await _db.Pengaduan
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null || !pengaduan.BisaDilihatOleh(idUser, IsAdmin))
            return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.IdPengaduan = vm.IdPengaduan;
            return View("Tanggapan", vm);
        }

        var tanggapan = new Tanggapan
        {
            IdPengaduan     = vm.IdPengaduan,
            IdUser          = idUser,
            Pengirim        = IsAdmin ? "admin" : "mahasiswa",
            IsiTanggapan    = vm.IsiTanggapan.Trim(),
            TanggalTanggapan = DateTime.Now
        };

        _db.Tanggapan.Add(tanggapan);

        // Notifikasi ke pihak lain
        int adminUserId = await _db.Users
            .Where(u => u.Role == "admin")
            .Select(u => u.IdUser)
            .FirstOrDefaultAsync();
        int penerimaNot = IsAdmin ? pengaduan.IdPelapor : (adminUserId > 0 ? adminUserId : 1);
        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser      = penerimaNot,
            IdPengaduan = vm.IdPengaduan,
            Pesan       = IsAdmin
                ? $"Tanggapan dari admin pada pengaduan #{vm.IdPengaduan}."
                : $"Tanggapan dari mahasiswa pada pengaduan #{vm.IdPengaduan}.",
            TanggalNotifikasi = tanggapan.TanggalTanggapan
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Tanggapan berhasil dikirim.";
        return RedirectToAction(nameof(Detail), new { id = vm.IdPengaduan });
    }

    // ============================================================
    //  UNDUH / LIHAT BUKTI (dengan cek hak akses)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Bukti(int id)
    {
        var idUser = AmbilIdUser();

        var bukti = await _db.BuktiPengaduan
            .AsNoTracking()
            .Include(b => b.Pengaduan)
            .FirstOrDefaultAsync(b => b.IdBukti == id);

        if (bukti?.Pengaduan is null || !bukti.Pengaduan.BisaDilihatOleh(idUser, IsAdmin))
            return NotFound();

        var path = _upload.AmbilPathLengkap(bukti.PathFile);
        if (!System.IO.File.Exists(path)) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(path, _upload.AmbilTipeKonten(bukti.PathFile));
    }

    // ============================================================
    //  Helper — isi data tampilan form Buat
    // ============================================================

    private async Task IsiDataTampilan(BuatPengaduanViewModel vm, int idUser)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.IdUser == idUser);
        vm.NamaPelapor = user?.Nama ?? string.Empty;
        vm.NpmPelapor  = user?.Npm  ?? string.Empty;

        vm.DaftarKategori = await _db.Kategori
            .AsNoTracking()
            .OrderBy(k => k.NamaKategori)
            .Select(k => new SelectListItem
            {
                Value = k.IdKategori.ToString(),
                Text  = k.NamaKategori
            })
            .ToListAsync();
    }
}
