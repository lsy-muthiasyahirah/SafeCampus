using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using System.Security.Claims;

namespace SafeCampus.Controllers;

[Authorize(Roles = RolePengguna.Verifikator)]
public class VerifikatorController : Controller
{
    private const int UkuranHalaman = 8;
    private readonly ApplicationDbContext _db;

    public VerifikatorController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int AmbilIdUser()
    {
        var klaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(klaim, out var id) ? id : 0;
    }

    // ============================================================
    //  DASHBOARD VERIFIKASI (Ringkasan + 5 Pengaduan Terbaru)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var vm = await BangunDashboardVmAsync(status: null, halaman: 1, ukuran: 5);
        return View(vm);
    }

    // ============================================================
    //  DAFTAR SEMUA PENGADUAN (Filter Status & Pagination)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Pengaduan(StatusLaporan? status, int halaman = 1)
    {
        var vm = await BangunDashboardVmAsync(status, halaman, UkuranHalaman);
        return View(vm);
    }

    // ============================================================
    //  ANTREAN VERIFIKASI (Khusus MenungguValidasi & ButuhInformasi)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> AntreanVerifikasi(StatusLaporan? status)
    {
        var query = _db.Pengaduan
            .AsNoTracking()
            .Where(p => p.Status == StatusLaporan.MenungguValidasi
                     || p.Status == StatusLaporan.ButuhInformasi);

        if (status is StatusLaporan.MenungguValidasi or StatusLaporan.ButuhInformasi)
            query = query.Where(p => p.Status == status.Value);

        var items = await query
            .OrderByDescending(p => p.TanggalPengaduan)
            .Select(p => new AdminDashboardItem
            {
                IdPengaduan = p.IdPengaduan,
                NamaPelapor = p.Pelapor != null ? p.Pelapor.Nama : "-",
                NamaKategori = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian = p.LokasiKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                Status = p.Status,
                JumlahTanggapan = p.DaftarTanggapan.Count
            })
            .ToListAsync();

        var vm = await BangunStatistikAsync();
        vm.Items = items;
        vm.FilterStatus = status;
        vm.TotalData = items.Count;

        return View("TindakLanjut", vm);
    }

    // Alias route lama agar link menu yang masih menunjuk ke /Verifikator/TindakLanjut tidak 404
    [HttpGet]
    public Task<IActionResult> TindakLanjut(StatusLaporan? status)
        => AntreanVerifikasi(status);

    // ============================================================
    //  KEPUTUSAN VERIFIKASI (Aktor 2: Valid / ButuhInformasi / Ditolak)
    // ============================================================

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Verifikasi(VerifikasiKeputusanViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null)
            return NotFound();

        if (pengaduan.Status is not (StatusLaporan.MenungguValidasi or StatusLaporan.ButuhInformasi))
        {
            TempData["Error"] = "Laporan ini sudah melewati tahap verifikasi dan tidak dapat diverifikasi ulang.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        if (vm.Keputusan is not (StatusLaporan.Valid or StatusLaporan.ButuhInformasi or StatusLaporan.Ditolak))
        {
            TempData["Error"] = "Verifikator hanya dapat menetapkan status Valid, Butuh Informasi, atau Ditolak.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        var catatan = vm.CatatanVerifikator?.Trim();
        var alasan = vm.AlasanPenolakan?.Trim();

        if (vm.Keputusan == StatusLaporan.Ditolak && string.IsNullOrWhiteSpace(alasan))
        {
            TempData["Error"] = "Alasan penolakan wajib diisi jika laporan ditolak.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        if (vm.Keputusan == StatusLaporan.ButuhInformasi && string.IsNullOrWhiteSpace(catatan))
        {
            TempData["Error"] = "Catatan permintaan informasi tambahan wajib diisi.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        int idVerifikator = AmbilIdUser();
        string namaPetugas = User.FindFirstValue(ClaimTypes.Name) ?? "Verifikator";
        var statusLama = pengaduan.Status;
        var waktuSekarang = DateTime.Now;

        DateTime? batasWaktu = vm.Keputusan == StatusLaporan.ButuhInformasi
            ? (vm.BatasWaktuBalasan ?? waktuSekarang.AddDays(3))
            : null;

        pengaduan.TetapkanHasilVerifikasi(
            idVerifikator: idVerifikator,
            statusBaru: vm.Keputusan,
            catatanVerifikator: catatan,
            alasanPenolakan: alasan,
            batasWaktuBalasan: batasWaktu);

        string keteranganRiwayat = vm.Keputusan switch
        {
            StatusLaporan.Valid => string.IsNullOrWhiteSpace(catatan)
                ? "Laporan dinyatakan Valid dan diteruskan (disposisi) ke Kemahasiswaan."
                : $"Laporan dinyatakan Valid dan diteruskan ke Kemahasiswaan. Catatan Verifikator: {catatan}",

            StatusLaporan.ButuhInformasi =>
                $"Membutuhkan informasi/bukti tambahan (batas waktu: {batasWaktu:dd/MM/yyyy HH:mm}). Catatan: {catatan}",

            StatusLaporan.Ditolak =>
                $"Laporan ditolak. Alasan: {alasan}",

            _ => string.Empty
        };

        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = statusLama.ToString(),
            StatusSesudahnya = vm.Keputusan.ToString(),
            DiubahOleh = $"{namaPetugas} (Verifikator)",
            TanggalPerubahan = waktuSekarang,
            Keterangan = keteranganRiwayat
        });

        if (vm.Keputusan == StatusLaporan.ButuhInformasi)
        {
            _db.Tanggapan.Add(new Tanggapan
            {
                IdPengaduan = pengaduan.IdPengaduan,
                IdUser = idVerifikator,
                Pengirim = RolePengguna.Verifikator,
                Konteks = "Verifikasi",
                IsiTanggapan = $"[Permintaan Informasi Tambahan - Batas: {batasWaktu:dd/MM/yyyy HH:mm}] {catatan}",
                TanggalTanggapan = waktuSekarang
            });

            _db.Notifikasi.Add(new Notifikasi
            {
                IdUser = pengaduan.IdPelapor,
                IdPengaduan = pengaduan.IdPengaduan,
                Pesan = $"Pengaduan #{pengaduan.IdPengaduan} membutuhkan informasi/bukti tambahan sebelum {batasWaktu:dd/MM/yyyy HH:mm}. Silakan lengkapi melalui menu Tanggapan.",
                TanggalNotifikasi = waktuSekarang
            });
        }
        else if (vm.Keputusan == StatusLaporan.Ditolak)
        {
            _db.Notifikasi.Add(new Notifikasi
            {
                IdUser = pengaduan.IdPelapor,
                IdPengaduan = pengaduan.IdPengaduan,
                Pesan = $"Pengaduan #{pengaduan.IdPengaduan} ditolak oleh Verifikator. Alasan: {alasan}",
                TanggalNotifikasi = waktuSekarang
            });
        }
        else if (vm.Keputusan == StatusLaporan.Valid)
        {
            _db.Notifikasi.Add(new Notifikasi
            {
                IdUser = pengaduan.IdPelapor,
                IdPengaduan = pengaduan.IdPengaduan,
                Pesan = $"Pengaduan #{pengaduan.IdPengaduan} dinyatakan Valid dan telah diteruskan ke pihak Kemahasiswaan.",
                TanggalNotifikasi = waktuSekarang
            });

            var kemahasiswaanIds = await _db.Users
                .Where(u => u.Role == RolePengguna.Kemahasiswaan)
                .Select(u => u.IdUser)
                .ToListAsync();

            foreach (var targetId in kemahasiswaanIds)
            {
                _db.Notifikasi.Add(new Notifikasi
                {
                    IdUser = targetId,
                    IdPengaduan = pengaduan.IdPengaduan,
                    Pesan = $"Kasus Valid baru (#{pengaduan.IdPengaduan}) telah didisposisikan oleh Verifikator dan siap ditangani.",
                    TanggalNotifikasi = waktuSekarang
                });
            }
        }

        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Keputusan verifikasi berhasil disimpan: status diubah menjadi \"{vm.Keputusan.Label()}\".";
        return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
    }

    // ============================================================
    //  KATEGORI PENGADUAN (Lihat, Tambah & Hapus Kategori)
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
            Deskripsi = string.IsNullOrWhiteSpace(vm.DeskripsiBaru) ? null : vm.DeskripsiBaru.Trim()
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

        var total = await query.CountAsync();
        var totalHalaman = Math.Max(1, (int)Math.Ceiling(total / (double)ukuran));
        halaman = Math.Clamp(halaman, 1, totalHalaman);

        var items = await query
            .OrderByDescending(p => p.TanggalPengaduan)
            .Skip((halaman - 1) * ukuran)
            .Take(ukuran)
            .Select(p => new AdminDashboardItem
            {
                IdPengaduan = p.IdPengaduan,
                NamaPelapor = p.Pelapor != null ? p.Pelapor.Nama : "-",
                NamaKategori = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian = p.LokasiKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                Status = p.Status,
                JumlahTanggapan = p.DaftarTanggapan.Count
            })
            .ToListAsync();

        var vm = await BangunStatistikAsync();
        vm.Items = items;
        vm.FilterStatus = status;
        vm.Halaman = halaman;
        vm.TotalHalaman = totalHalaman;
        vm.TotalData = total;

        return vm;
    }

    private async Task<AdminDashboardViewModel> BangunStatistikAsync()
    {
        var semua = _db.Pengaduan.AsNoTracking();
        return new AdminDashboardViewModel
        {
            JumlahTotal = await semua.CountAsync(),
            JumlahMenunggu = await semua.CountAsync(p => p.Status == StatusLaporan.MenungguValidasi),
            JumlahButuhInfo = await semua.CountAsync(p => p.Status == StatusLaporan.ButuhInformasi),
            JumlahValid = await semua.CountAsync(p => p.Status == StatusLaporan.Valid),
            JumlahDiproses = await semua.CountAsync(p => p.Status == StatusLaporan.Diproses),
            JumlahSelesai = await semua.CountAsync(p => p.Status == StatusLaporan.Selesai),
            JumlahDitolak = await semua.CountAsync(p => p.Status == StatusLaporan.Ditolak)
        };
    }

    private Task<List<AdminKategoriItem>> AmbilDaftarKategoriAsync()
        => _db.Kategori
            .AsNoTracking()
            .OrderBy(k => k.NamaKategori)
            .Select(k => new AdminKategoriItem
            {
                IdKategori = k.IdKategori,
                NamaKategori = k.NamaKategori,
                Deskripsi = k.Deskripsi,
                JumlahPengaduan = k.Pengaduan.Count
            })
            .ToListAsync();
}