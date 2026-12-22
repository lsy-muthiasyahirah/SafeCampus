using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using SafeCampus.Services;
using System.Security.Claims;

namespace SafeCampus.Controllers;

/// <summary>
/// Controller bersama untuk 3 aktor:
///  - Aktor 1 (mahasiswa)     : dashboard, riwayat, buat laporan, balas permintaan informasi / pendampingan
///  - Aktor 2 (verifikator)   : membuka detail laporan & berdialog saat verifikasi
///  - Aktor 3 (kemahasiswaan) : membuka detail kasus valid & berdialog di ruang pendampingan
/// Aksi keputusan (verifikasi, klaim, penutupan) ada di VerifikatorController / KemahasiswaanController.
/// </summary>
[Authorize]
public class PengaduanController : Controller
{
    private const int UkuranHalaman = 8;

    private readonly ApplicationDbContext _db;
    private readonly IFileUploadService _upload;
    private readonly ILogger<PengaduanController> _logger;

    public PengaduanController(
        ApplicationDbContext db,
        IFileUploadService upload,
        ILogger<PengaduanController> logger)
    {
        _db = db;
        _upload = upload;
        _logger = logger;
    }

    // ============================================================
    //  Helper identitas & role
    // ============================================================

    private int AmbilIdUser()
    {
        var klaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(klaim, out var id) ? id : 0;
    }

    private string RoleAktif => (User.FindFirstValue(ClaimTypes.Role) ?? string.Empty).ToLowerInvariant();
    private bool IsMahasiswa => RoleAktif == RolePengguna.Mahasiswa;
    private bool IsVerifikator => RoleAktif == RolePengguna.Verifikator;
    private bool IsKemahasiswaan => RoleAktif == RolePengguna.Kemahasiswaan;

    private IActionResult RedirectPetugas()
        => IsVerifikator
            ? RedirectToAction("Index", "Verifikator")
            : RedirectToAction("Index", "Kemahasiswaan");

    // ============================================================
    //  DASHBOARD MAHASISWA (Aktor 1)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Dashboard(string? tab = "semua", int? selectedId = null)
    {
        if (!IsMahasiswa)
            return RedirectPetugas();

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

        // Laporan yang menunggu balasan mahasiswa (status ButuhInformasi)
        ViewBag.PerluDilengkapi = await _db.Pengaduan.AsNoTracking()
            .CountAsync(p => p.IdPelapor == idUser && p.Status == StatusLaporan.ButuhInformasi);

        return View(vm);
    }

    [HttpGet]
    public IActionResult Index(StatusLaporan? status, int halaman = 1)
        => IsMahasiswa ? RedirectToAction(nameof(Dashboard)) : RedirectPetugas();

    // ============================================================
    //  RIWAYAT MAHASISWA
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Riwayat(string? tab = null, StatusLaporan? status = null, int halaman = 1)
    {
        if (!IsMahasiswa)
            return RedirectPetugas();

        var idUser = AmbilIdUser();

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

        var total = await query.CountAsync();
        var totalHalaman = Math.Max(1, (int)Math.Ceiling(total / (double)UkuranHalaman));
        halaman = Math.Clamp(halaman, 1, totalHalaman);

        var items = await query
            .OrderByDescending(p => p.TanggalPengaduan)
            .Skip((halaman - 1) * UkuranHalaman)
            .Take(UkuranHalaman)
            .Select(p => new RiwayatItem
            {
                IdPengaduan = p.IdPengaduan,
                NamaKategori = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian = p.LokasiKejadian,
                TanggalKejadian = p.TanggalKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                Status = p.Status,
                JumlahBukti = p.DaftarBukti.Count
            })
            .ToListAsync();

        return View(new RiwayatPengaduanViewModel
        {
            Items = items,
            FilterTab = tab,
            Halaman = halaman,
            TotalHalaman = totalHalaman,
            TotalData = total
        });
    }

    // ============================================================
    //  BUAT PENGADUAN (Aktor 1) -> status MenungguValidasi
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Buat()
    {
        if (!IsMahasiswa)
            return RedirectPetugas();

        var vm = new BuatPengaduanViewModel();
        await IsiDataTampilan(vm, AmbilIdUser());
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(30_000_000)]
    public async Task<IActionResult> Buat(BuatPengaduanViewModel vm)
    {
        if (!IsMahasiswa)
            return RedirectPetugas();

        var idUser = AmbilIdUser();
        var files = vm.Bukti?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>();

        if (files.Count == 0)
            ModelState.AddModelError(nameof(BuatPengaduanViewModel.Bukti), "Bukti pendukung wajib diunggah.");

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

            // Bersihkan data pelaku sesuai pilihan pelapor
            var namaPelaku = vm.MengenalPelaku && !string.IsNullOrWhiteSpace(vm.NamaPelaku)
                ? vm.NamaPelaku.Trim()
                : null;

            var jurusanPelaku = vm.AsalPelaku is AsalPelaku.Mahasiswa or AsalPelaku.Dosen
                                && !string.IsNullOrWhiteSpace(vm.JurusanPelaku)
                ? vm.JurusanPelaku.Trim()
                : null;

            var pengaduan = new Pengaduan
            {
                IdPelapor = idUser,
                IdKategori = vm.IdKategori!.Value,
                NamaKorban = vm.NamaKorban.Trim(),
                NpmKorban = vm.NpmKorban.Trim(),
                TanggalKejadian = vm.TanggalKejadian!.Value.Date,
                TanggalPengaduan = DateTime.Now,
                LokasiKejadian = vm.LokasiKejadian.Trim(),
                MengenalPelaku = vm.MengenalPelaku,
                AsalPelaku = vm.AsalPelaku,
                NamaPelaku = namaPelaku,
                JurusanPelaku = jurusanPelaku,
                KeteranganPelaku = string.IsNullOrWhiteSpace(vm.KeteranganPelaku) ? null : vm.KeteranganPelaku.Trim(),
                Deskripsi = vm.Deskripsi.Trim(),
                DaftarBukti = bukti
            };

            pengaduan.DaftarRiwayat.Add(new RiwayatStatus
            {
                StatusSesudahnya = StatusLaporan.MenungguValidasi.ToString(),
                DiubahOleh = $"{User.FindFirstValue(ClaimTypes.Name) ?? "Pelapor"} (Pelapor)",
                Keterangan = "Pengaduan berhasil dikirim dan menunggu verifikasi bukti."
            });

            _db.Pengaduan.Add(pengaduan);
            await _db.SaveChangesAsync();

            // Notifikasi ke seluruh Verifikator (Aktor 2)
            await NotifikasiKeRoleAsync(RolePengguna.Verifikator, pengaduan.IdPengaduan,
                $"Pengaduan baru #{pengaduan.IdPengaduan} masuk dan menunggu verifikasi bukti.", pengaduan.TanggalPengaduan);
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
    //  DETAIL PENGADUAN (dipakai ketiga aktor, tampilan menyesuaikan role)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var idUser = AmbilIdUser();

        var pengaduan = await _db.Pengaduan
            .AsNoTracking()
            .Include(p => p.Kategori)
            .Include(p => p.Pelapor)
            .Include(p => p.Verifikator)
            .Include(p => p.Kemahasiswaan)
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
        if (pengaduan is null || !pengaduan.BisaDilihatOleh(idUser, RoleAktif))
            return NotFound();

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
    //  TANGGAPAN / RUANG PENDAMPINGAN
    //   - Verifikasi    : Verifikator <-> Pelapor (status MenungguValidasi / ButuhInformasi)
    //   - Pendampingan  : Kemahasiswaan <-> Pelapor (status Diproses)
    // ============================================================

    private string? TentukanKonteks(Pengaduan p, int idUser)
    {
        if (IsMahasiswa && p.DimilikiOleh(idUser))
        {
            if (p.Status == StatusLaporan.ButuhInformasi) return "Verifikasi";
            if (p.Status == StatusLaporan.Diproses) return "Pendampingan";
            return null;
        }

        if (IsVerifikator && (p.Status == StatusLaporan.MenungguValidasi || p.Status == StatusLaporan.ButuhInformasi))
            return "Verifikasi";

        if (IsKemahasiswaan && p.Status == StatusLaporan.Diproses)
            return "Pendampingan";

        return null;
    }

    [HttpGet]
    public async Task<IActionResult> Tanggapan(int id)
    {
        var idUser = AmbilIdUser();
        var pengaduan = await _db.Pengaduan.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPengaduan == id);

        if (pengaduan is null || !pengaduan.BisaDilihatOleh(idUser, RoleAktif))
            return NotFound();

        var konteks = TentukanKonteks(pengaduan, idUser);
        if (konteks is null)
        {
            TempData["Error"] = "Tanggapan belum dapat dikirim pada tahap ini.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        ViewBag.Status = pengaduan.Status;
        ViewBag.BatasWaktu = pengaduan.BatasWaktuBalasan;
        return View(new KirimTanggapanViewModel { IdPengaduan = id, Konteks = konteks });
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(30_000_000)]
    public async Task<IActionResult> KirimTanggapan(KirimTanggapanViewModel vm)
    {
        var idUser = AmbilIdUser();
        var pengaduan = await _db.Pengaduan
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null || !pengaduan.BisaDilihatOleh(idUser, RoleAktif))
            return NotFound();

        var konteks = TentukanKonteks(pengaduan, idUser);
        if (konteks is null)
        {
            TempData["Error"] = "Tanggapan belum dapat dikirim pada tahap ini.";
            return RedirectToAction(nameof(Detail), new { id = vm.IdPengaduan });
        }

        vm.Konteks = konteks;

        var files = IsMahasiswa
            ? vm.BuktiTambahan?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>()
            : new List<IFormFile>();

        foreach (var pesan in await _upload.ValidasiAsync(files))
            ModelState.AddModelError(nameof(KirimTanggapanViewModel.BuktiTambahan), pesan);

        if (!ModelState.IsValid)
        {
            ViewBag.Status = pengaduan.Status;
            ViewBag.BatasWaktu = pengaduan.BatasWaktuBalasan;
            return View("Tanggapan", vm);
        }

        var waktu = DateTime.Now;
        List<BuktiPengaduan> buktiBaru = new();

        try
        {
            if (files.Count > 0)
            {
                buktiBaru = await _upload.SimpanAsync(files);
                foreach (var b in buktiBaru)
                {
                    b.IdPengaduan = pengaduan.IdPengaduan;
                    _db.BuktiPengaduan.Add(b);
                }
            }

            _db.Tanggapan.Add(new Tanggapan
            {
                IdPengaduan = vm.IdPengaduan,
                IdUser = idUser,
                Pengirim = RoleAktif,
                Konteks = konteks,
                IsiTanggapan = vm.IsiTanggapan.Trim(),
                TanggalTanggapan = waktu
            });

            string namaPengirim = User.FindFirstValue(ClaimTypes.Name) ?? RoleAktif;

            if (IsMahasiswa)
            {
                if (pengaduan.Status == StatusLaporan.ButuhInformasi)
                {
                    pengaduan.UbahStatus(StatusLaporan.MenungguValidasi);
                    pengaduan.BatasWaktuBalasan = null;

                    pengaduan.DaftarRiwayat.Add(new RiwayatStatus
                    {
                        StatusSebelumnya = StatusLaporan.ButuhInformasi.ToString(),
                        StatusSesudahnya = StatusLaporan.MenungguValidasi.ToString(),
                        DiubahOleh = $"{namaPengirim} (Pelapor)",
                        TanggalPerubahan = waktu,
                        Keterangan = buktiBaru.Count > 0
                            ? $"Pelapor melengkapi informasi dan melampirkan {buktiBaru.Count} bukti tambahan. Menunggu verifikasi ulang."
                            : "Pelapor melengkapi informasi tambahan. Menunggu verifikasi ulang."
                    });

                    await _db.SaveChangesAsync();
                    await NotifikasiKeRoleAsync(RolePengguna.Verifikator, pengaduan.IdPengaduan,
                        $"Tanggapan dari mahasiswa pada pengaduan #{pengaduan.IdPengaduan}: informasi tambahan telah dilengkapi, siap diverifikasi ulang.", waktu);
                }
                else
                {
                    await _db.SaveChangesAsync();
                    await NotifikasiKeUserAsync(pengaduan.IdKemahasiswaan, RolePengguna.Kemahasiswaan, pengaduan.IdPengaduan,
                        $"Tanggapan dari mahasiswa pada pendampingan pengaduan #{pengaduan.IdPengaduan}.", waktu);
                }
            }
            else
            {
                await _db.SaveChangesAsync();

                var peran = IsVerifikator ? "Verifikator" : "Kemahasiswaan";
                _db.Notifikasi.Add(new Notifikasi
                {
                    IdUser = pengaduan.IdPelapor,
                    IdPengaduan = pengaduan.IdPengaduan,
                    Pesan = $"Tanggapan dari {peran} pada pengaduan #{pengaduan.IdPengaduan}.",
                    TanggalNotifikasi = waktu
                });
            }

            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gagal menyimpan tanggapan");
            _upload.Hapus(buktiBaru.Select(b => b.PathFile));
            TempData["Error"] = "Tanggapan gagal disimpan. Silakan coba lagi.";
            return RedirectToAction(nameof(Detail), new { id = vm.IdPengaduan });
        }

        TempData["Sukses"] = IsMahasiswa && pengaduan.Status == StatusLaporan.MenungguValidasi
            ? "Informasi tambahan terkirim. Laporanmu akan diverifikasi ulang."
            : "Tanggapan berhasil dikirim.";
        return RedirectToAction(nameof(Detail), new { id = vm.IdPengaduan });
    }

    // ============================================================
    //  UNDUH / LIHAT BUKTI (dengan cek hak akses per role)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Bukti(int id)
    {
        var idUser = AmbilIdUser();

        var bukti = await _db.BuktiPengaduan
            .AsNoTracking()
            .Include(b => b.Pengaduan)
            .FirstOrDefaultAsync(b => b.IdBukti == id);

        if (bukti?.Pengaduan is null || !bukti.Pengaduan.BisaDilihatOleh(idUser, RoleAktif))
            return NotFound();

        var path = _upload.AmbilPathLengkap(bukti.PathFile);
        if (!System.IO.File.Exists(path)) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(path, _upload.AmbilTipeKonten(bukti.PathFile));
    }

    // ============================================================
    //  Helper
    // ============================================================

    private async Task NotifikasiKeRoleAsync(string role, int idPengaduan, string pesan, DateTime waktu)
    {
        var ids = await _db.Users
            .Where(u => u.Role == role)
            .Select(u => u.IdUser)
            .ToListAsync();

        foreach (var idTarget in ids)
        {
            _db.Notifikasi.Add(new Notifikasi
            {
                IdUser = idTarget,
                IdPengaduan = idPengaduan,
                Pesan = pesan,
                TanggalNotifikasi = waktu
            });
        }
    }

    private async Task NotifikasiKeUserAsync(int? idUser, string roleCadangan, int idPengaduan, string pesan, DateTime waktu)
    {
        if (idUser.HasValue)
        {
            _db.Notifikasi.Add(new Notifikasi
            {
                IdUser = idUser.Value,
                IdPengaduan = idPengaduan,
                Pesan = pesan,
                TanggalNotifikasi = waktu
            });
            return;
        }

        await NotifikasiKeRoleAsync(roleCadangan, idPengaduan, pesan, waktu);
    }

    private async Task IsiDataTampilan(BuatPengaduanViewModel vm, int idUser)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.IdUser == idUser);
        vm.NamaPelapor = user?.Nama ?? string.Empty;
        vm.NpmPelapor = user?.Npm ?? string.Empty;

        vm.DaftarKategori = await _db.Kategori
            .AsNoTracking()
            .OrderBy(k => k.NamaKategori)
            .Select(k => new SelectListItem
            {
                Value = k.IdKategori.ToString(),
                Text = k.NamaKategori
            })
            .ToListAsync();

        vm.DaftarJurusan = await _db.Jurusan
            .AsNoTracking()
            .OrderBy(j => j.NamaJurusan)
            .Select(j => new SelectListItem
            {
                Value = j.NamaJurusan,
                Text = j.NamaJurusan
            })
            .ToListAsync();
    }
}
