using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;
using System.Security.Claims;

namespace SafeCampus.Controllers;

[Authorize(Roles = RolePengguna.Kemahasiswaan)]
public class KemahasiswaanController : Controller
{
    private const int UkuranHalaman = 8;
    private readonly ApplicationDbContext _db;

    public KemahasiswaanController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int AmbilIdUser()
    {
        var klaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(klaim, out var id) ? id : 0;
    }

    private string AmbilNamaUser()
        => User.FindFirstValue(ClaimTypes.Name) ?? "Kemahasiswaan";

    // ============================================================
    //  LANGKAH 1: DASHBOARD & KOTAK MASUK KASUS VALID (Filter Kategori & Status)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Index(StatusLaporan? status, int? kategoriId, int halaman = 1)
    {
        // Aktor 3 (Kemahasiswaan) HANYA melihat kasus yang sudah lolos verifikasi
        var query = _db.Pengaduan
            .AsNoTracking()
            .Where(p => p.Status == StatusLaporan.Valid
                     || p.Status == StatusLaporan.Diproses
                     || p.Status == StatusLaporan.Selesai);

        if (status is StatusLaporan.Valid or StatusLaporan.Diproses or StatusLaporan.Selesai)
            query = query.Where(p => p.Status == status.Value);

        if (kategoriId.HasValue)
            query = query.Where(p => p.IdKategori == kategoriId.Value);

        var total = await query.CountAsync();
        var totalHalaman = Math.Max(1, (int)Math.Ceiling(total / (double)UkuranHalaman));
        halaman = Math.Clamp(halaman, 1, totalHalaman);

        var items = await query
            .OrderByDescending(p => p.TanggalVerifikasi ?? p.TanggalPengaduan)
            .Skip((halaman - 1) * UkuranHalaman)
            .Take(UkuranHalaman)
            .Select(p => new KemahasiswaanDashboardItem
            {
                IdPengaduan = p.IdPengaduan,
                NamaPelapor = p.Pelapor != null ? p.Pelapor.Nama : "-",
                NamaKorban = p.NamaKorban,
                NamaKategori = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian = p.LokasiKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                TanggalVerifikasi = p.TanggalVerifikasi,
                Status = p.Status,
                JenisPenanganan = p.JenisPenanganan,
                NamaKemahasiswaan = p.Kemahasiswaan != null ? p.Kemahasiswaan.Nama : null,
                JumlahTanggapan = p.DaftarTanggapan.Count(t => t.Konteks == "Pendampingan")
            })
            .ToListAsync();

        var daftarKategori = await _db.Kategori
            .AsNoTracking()
            .OrderBy(k => k.NamaKategori)
            .Select(k => new SelectListItem
            {
                Value = k.IdKategori.ToString(),
                Text = k.NamaKategori
            })
            .ToListAsync();

        var semua = _db.Pengaduan.AsNoTracking();
        var vm = new KemahasiswaanDashboardViewModel
        {
            Items = items,
            FilterStatus = status,
            FilterKategoriId = kategoriId,
            DaftarKategori = daftarKategori,
            Halaman = halaman,
            TotalHalaman = totalHalaman,
            TotalData = total,
            JumlahAntreanValid = await semua.CountAsync(p => p.Status == StatusLaporan.Valid),
            JumlahDiproses = await semua.CountAsync(p => p.Status == StatusLaporan.Diproses),
            JumlahSelesai = await semua.CountAsync(p => p.Status == StatusLaporan.Selesai)
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Detail(int id)
        => RedirectToAction("Detail", "Pengaduan", new { id });

    // ============================================================
    //  RUANG PENDAMPINGAN: daftar kasus berstatus Diproses beserta jumlah pesan pendampingan
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Pendampingan()
    {
        var items = await _db.Pengaduan
            .AsNoTracking()
            .Where(p => p.Status == StatusLaporan.Diproses)
            .OrderByDescending(p => p.TanggalVerifikasi ?? p.TanggalPengaduan)
            .Select(p => new KemahasiswaanDashboardItem
            {
                IdPengaduan = p.IdPengaduan,
                NamaPelapor = p.Pelapor != null ? p.Pelapor.Nama : "-",
                NamaKorban = p.NamaKorban,
                NamaKategori = p.Kategori != null ? p.Kategori.NamaKategori : "-",
                LokasiKejadian = p.LokasiKejadian,
                TanggalPengaduan = p.TanggalPengaduan,
                TanggalVerifikasi = p.TanggalVerifikasi,
                Status = p.Status,
                JenisPenanganan = p.JenisPenanganan,
                NamaKemahasiswaan = p.Kemahasiswaan != null ? p.Kemahasiswaan.Nama : null,
                JumlahTanggapan = p.DaftarTanggapan.Count(t => t.Konteks == "Pendampingan")
            })
            .ToListAsync();

        return View(items);
    }

    // ============================================================
    //  LANGKAH 2: ASESMEN & KLAIM PENANGANAN (Valid -> Diproses)
    // ============================================================

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MulaiTangani(MulaiTanganiViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null)
            return NotFound();

        if (pengaduan.Status != StatusLaporan.Valid)
        {
            TempData["Error"] = "Hanya kasus berstatus Valid yang dapat diklaim untuk ditangani.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        int idPetugas = AmbilIdUser();
        string namaPetugas = AmbilNamaUser();
        var waktu = DateTime.Now;

        pengaduan.MulaiDitangani(idPetugas, vm.JenisPenanganan);

        var keterangan = $"Kasus mulai ditangani oleh Kemahasiswaan dengan layanan: {vm.JenisPenanganan.Label()}.";
        if (!string.IsNullOrWhiteSpace(vm.CatatanAwal))
            keterangan += $" Catatan awal: {vm.CatatanAwal.Trim()}";

        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = StatusLaporan.Valid.ToString(),
            StatusSesudahnya = StatusLaporan.Diproses.ToString(),
            DiubahOleh = $"{namaPetugas} (Kemahasiswaan)",
            TanggalPerubahan = waktu,
            Keterangan = keterangan
        });

        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan = $"Pengaduan #{pengaduan.IdPengaduan} kini sedang diproses oleh Kemahasiswaan ({vm.JenisPenanganan.Label()}). Ruang Pendampingan telah dibuka.",
            TanggalNotifikasi = waktu
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Kasus #{pengaduan.IdPengaduan} berhasil diklaim dan berstatus Diproses ({vm.JenisPenanganan.Label()}).";
        return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
    }

    // ============================================================
    //  LANGKAH 4A: PENCATATAN PROGRES (Log Tindak Lanjut ke RiwayatStatus)
    // ============================================================

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TambahLogProgres(TambahLogProgresViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null)
            return NotFound();

        if (pengaduan.Status != StatusLaporan.Diproses)
        {
            TempData["Error"] = "Log progres hanya dapat ditambahkan pada kasus yang sedang Diproses.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Keterangan progres wajib diisi (minimal 5 karakter).";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        var waktu = DateTime.Now;

        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = StatusLaporan.Diproses.ToString(),
            StatusSesudahnya = StatusLaporan.Diproses.ToString(),
            DiubahOleh = $"{AmbilNamaUser()} (Kemahasiswaan)",
            TanggalPerubahan = waktu,
            Keterangan = vm.Keterangan.Trim()
        });

        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan = $"Pembaruan progres pada pengaduan #{pengaduan.IdPengaduan}: {vm.Keterangan.Trim()}",
            TanggalNotifikasi = waktu
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Log progres tindak lanjut berhasil dicatat.";
        return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
    }

    // ============================================================
    //  LANGKAH 4B: CATATAN TINDAK LANJUT, PENDAMPINGAN & RUJUKAN
    // ============================================================

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SimpanCatatanTindakLanjut(int idPengaduan, string tindakan, string hasil)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == idPengaduan);

        if (pengaduan is null)
            return NotFound();

        if (pengaduan.Status != StatusLaporan.Diproses)
        {
            TempData["Error"] = "Catatan tindak lanjut hanya dapat ditambahkan saat kasus berstatus Diproses.";
            return RedirectToAction("Detail", "Pengaduan", new { id = idPengaduan });
        }

        if (string.IsNullOrWhiteSpace(tindakan) || string.IsNullOrWhiteSpace(hasil))
        {
            TempData["Error"] = "Tindakan dan hasil tindak lanjut wajib diisi.";
            return RedirectToAction("Detail", "Pengaduan", new { id = idPengaduan });
        }

        var waktu = DateTime.Now;

        _db.CatatanTindakLanjut.Add(new CatatanTindakLanjut
        {
            IdPengaduan = idPengaduan,
            IdAdmin = AmbilIdUser(),
            Tindakan = tindakan.Trim(),
            Hasil = hasil.Trim(),
            TanggalTindakan = waktu
        });

        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = StatusLaporan.Diproses.ToString(),
            StatusSesudahnya = StatusLaporan.Diproses.ToString(),
            DiubahOleh = $"{AmbilNamaUser()} (Kemahasiswaan)",
            TanggalPerubahan = waktu,
            Keterangan = $"Tindak lanjut: {tindakan.Trim()} — Hasil: {hasil.Trim()}"
        });

        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = idPengaduan,
            Pesan = $"Kemahasiswaan menambahkan catatan tindak lanjut pada pengaduan #{idPengaduan}.",
            TanggalNotifikasi = waktu
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Catatan tindak lanjut berhasil disimpan.";
        return RedirectToAction("Detail", "Pengaduan", new { id = idPengaduan });
    }

    [HttpGet]
    public async Task<IActionResult> TambahPendampingan(int idPengaduan)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.Pelapor)
            .Include(p => p.Kategori)
            .FirstOrDefaultAsync(p => p.IdPengaduan == idPengaduan);

        if (pengaduan is null) return NotFound();

        if (pengaduan.Status != StatusLaporan.Diproses)
        {
            TempData["Error"] = "Catatan pendampingan hanya dapat ditambahkan saat kasus berstatus Diproses.";
            return RedirectToAction("Detail", "Pengaduan", new { id = idPengaduan });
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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TambahPendampingan(CatatanPendampinganViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.Pelapor)
            .Include(p => p.Kategori)
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null) return NotFound();

        if (!ModelState.IsValid)
        {
            vm.NamaPelapor = pengaduan.Pelapor?.Nama;
            vm.NamaKategori = pengaduan.Kategori?.NamaKategori;
            return View(vm);
        }

        int idPetugas = AmbilIdUser();
        if (idPetugas <= 0) return Forbid();

        var waktu = DateTime.Now;

        _db.CatatanPendampingan.Add(new CatatanPendampingan
        {
            IdPengaduan = vm.IdPengaduan,
            IdAdmin = idPetugas,
            JenisPendampingan = vm.JenisPendampingan.Trim(),
            Deskripsi = vm.Deskripsi.Trim(),
            Hasil = vm.Hasil.Trim(),
            TanggalPendampingan = vm.TanggalPendampingan
        });

        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = pengaduan.Status.ToString(),
            StatusSesudahnya = pengaduan.Status.ToString(),
            DiubahOleh = $"{AmbilNamaUser()} (Kemahasiswaan)",
            TanggalPerubahan = waktu,
            Keterangan = $"Pendampingan ({vm.JenisPendampingan.Trim()}): {vm.Hasil.Trim()}"
        });

        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan = $"Kemahasiswaan menambahkan catatan pendampingan ({vm.JenisPendampingan.Trim()}) pada pengaduan #{pengaduan.IdPengaduan}.",
            TanggalNotifikasi = waktu
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Catatan pendampingan berhasil disimpan.";
        return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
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

        if (pengaduan is null) return NotFound();

        if (pengaduan.Status != StatusLaporan.Diproses)
        {
            TempData["Error"] = "Rujukan hanya dapat ditambahkan saat kasus berstatus Diproses.";
            return RedirectToAction("Detail", "Pengaduan", new { id = idPengaduan });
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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TambahRujukan(RujukanViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.Pelapor)
            .Include(p => p.Kategori)
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null) return NotFound();

        if (!ModelState.IsValid)
        {
            vm.NamaPelapor = pengaduan.Pelapor?.Nama;
            vm.NamaKategori = pengaduan.Kategori?.NamaKategori;
            return View(vm);
        }

        int idPetugas = AmbilIdUser();
        if (idPetugas <= 0) return Forbid();

        var waktu = DateTime.Now;

        _db.Rujukan.Add(new Rujukan
        {
            IdPengaduan = vm.IdPengaduan,
            IdAdmin = idPetugas,
            NamaInstansi = vm.NamaInstansi.Trim(),
            JenisLayanan = vm.JenisLayanan?.Trim() ?? string.Empty,
            Alasan = vm.Alasan.Trim(),
            TanggalRujukan = vm.TanggalRujukan,
            Keterangan = vm.Keterangan?.Trim()
        });

        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = pengaduan.Status.ToString(),
            StatusSesudahnya = pengaduan.Status.ToString(),
            DiubahOleh = $"{AmbilNamaUser()} (Kemahasiswaan)",
            TanggalPerubahan = waktu,
            Keterangan = $"Rujukan dibuat ke {vm.NamaInstansi.Trim()} ({vm.JenisLayanan?.Trim()})."
        });

        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan = $"Kemahasiswaan menambahkan rujukan ke {vm.NamaInstansi.Trim()} pada pengaduan #{pengaduan.IdPengaduan}.",
            TanggalNotifikasi = waktu
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = "Data rujukan berhasil disimpan.";
        return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
    }

    // ============================================================
    //  LANGKAH 5: PENYELESAIAN & PENUTUPAN KASUS (Diproses -> Selesai)
    // ============================================================

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SelesaikanKasus(SelesaikanKasusViewModel vm)
    {
        var pengaduan = await _db.Pengaduan
            .Include(p => p.DaftarRiwayat)
            .FirstOrDefaultAsync(p => p.IdPengaduan == vm.IdPengaduan);

        if (pengaduan is null)
            return NotFound();

        if (pengaduan.Status != StatusLaporan.Diproses)
        {
            TempData["Error"] = "Kasus hanya dapat diselesaikan jika berstatus Diproses.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Ringkasan hasil penanganan wajib diisi (minimal 10 karakter) sebelum menutup kasus.";
            return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
        }

        var waktu = DateTime.Now;
        var ringkasan = vm.RingkasanPenyelesaian.Trim();

        pengaduan.SelesaikanKasus(ringkasan);

        pengaduan.DaftarRiwayat.Add(new RiwayatStatus
        {
            StatusSebelumnya = StatusLaporan.Diproses.ToString(),
            StatusSesudahnya = StatusLaporan.Selesai.ToString(),
            DiubahOleh = $"{AmbilNamaUser()} (Kemahasiswaan)",
            TanggalPerubahan = waktu,
            Keterangan = $"Kasus selesai ditangani. Ringkasan hasil: {ringkasan}"
        });

        _db.Notifikasi.Add(new Notifikasi
        {
            IdUser = pengaduan.IdPelapor,
            IdPengaduan = pengaduan.IdPengaduan,
            Pesan = $"Penanganan pengaduan #{pengaduan.IdPengaduan} telah selesai. Silakan lihat ringkasan hasil penanganan pada halaman detail.",
            TanggalNotifikasi = waktu
        });

        if (pengaduan.IdVerifikator.HasValue)
        {
            _db.Notifikasi.Add(new Notifikasi
            {
                IdUser = pengaduan.IdVerifikator.Value,
                IdPengaduan = pengaduan.IdPengaduan,
                Pesan = $"Pengaduan #{pengaduan.IdPengaduan} telah diselesaikan oleh Kemahasiswaan.",
                TanggalNotifikasi = waktu
            });
        }

        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Kasus #{pengaduan.IdPengaduan} berhasil diselesaikan dan ditutup.";
        return RedirectToAction("Detail", "Pengaduan", new { id = vm.IdPengaduan });
    }

    // ============================================================
    //  KELOLA AKUN MAHASISWA (Lihat, Tambah, Hapus — khusus Kemahasiswaan)
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> Mahasiswa(string? cari, int? jurusanId)
    {
        var query = _db.Users
            .AsNoTracking()
            .Where(u => u.Role == RolePengguna.Mahasiswa);

        if (!string.IsNullOrWhiteSpace(cari))
        {
            var keyword = cari.Trim().ToLower();
            query = query.Where(u =>
                u.Nama.ToLower().Contains(keyword) ||
                u.Npm.ToLower().Contains(keyword) ||
                u.Email.ToLower().Contains(keyword));
        }

        if (jurusanId.HasValue)
            query = query.Where(u => u.JurusanId == jurusanId.Value);

        var items = await query
            .OrderBy(u => u.Nama)
            .Select(u => new MahasiswaItem
            {
                IdUser = u.IdUser,
                Nama = u.Nama,
                Npm = u.Npm,
                Email = u.Email,
                NamaJurusan = u.Jurusan != null ? u.Jurusan.NamaJurusan : "-",
                JumlahPengaduan = u.Pengaduan.Count
            })
            .ToListAsync();

        var vm = new KelolaMahasiswaViewModel
        {
            Items = items,
            KataKunci = cari,
            FilterJurusanId = jurusanId,
            DaftarJurusan = await AmbilOpsiJurusanAsync()
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> TambahMahasiswa()
    {
        var vm = new TambahMahasiswaViewModel
        {
            JurusanOptions = await AmbilOpsiJurusanAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TambahMahasiswa(TambahMahasiswaViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.JurusanOptions = await AmbilOpsiJurusanAsync();
            return View(vm);
        }

        var npm = vm.Npm.Trim();
        var email = vm.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Npm == npm))
        {
            ModelState.AddModelError(nameof(vm.Npm), "NPM tersebut sudah terdaftar.");
            vm.JurusanOptions = await AmbilOpsiJurusanAsync();
            return View(vm);
        }

        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == email))
        {
            ModelState.AddModelError(nameof(vm.Email), "Email tersebut sudah terdaftar.");
            vm.JurusanOptions = await AmbilOpsiJurusanAsync();
            return View(vm);
        }

        _db.Users.Add(new User
        {
            Nama = vm.Nama.Trim(),
            Npm = npm,
            Email = email,
            Password = vm.Password,
            Role = RolePengguna.Mahasiswa,
            JurusanId = vm.JurusanId
        });

        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Akun mahasiswa \"{vm.Nama.Trim()}\" (NPM: {npm}) berhasil ditambahkan.";
        return RedirectToAction(nameof(Mahasiswa));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HapusMahasiswa(int id)
    {
        var mahasiswa = await _db.Users
            .Include(u => u.Pengaduan)
            .FirstOrDefaultAsync(u => u.IdUser == id && u.Role == RolePengguna.Mahasiswa);

        if (mahasiswa is null)
            return NotFound();

        // Lindungi arsip laporan agar pengaduan tidak ikut terhapus karena Cascade Delete
        if (mahasiswa.Pengaduan.Any())
        {
            TempData["Error"] = $"Akun \"{mahasiswa.Nama}\" tidak dapat dihapus karena masih memiliki {mahasiswa.Pengaduan.Count} riwayat pengaduan.";
            return RedirectToAction(nameof(Mahasiswa));
        }

        _db.Users.Remove(mahasiswa);
        await _db.SaveChangesAsync();

        TempData["Sukses"] = $"Akun mahasiswa \"{mahasiswa.Nama}\" berhasil dihapus.";
        return RedirectToAction(nameof(Mahasiswa));
    }

    private Task<List<SelectListItem>> AmbilOpsiJurusanAsync()
        => _db.Jurusan
            .AsNoTracking()
            .OrderBy(j => j.NamaJurusan)
            .Select(j => new SelectListItem
            {
                Value = j.Id.ToString(),
                Text = j.NamaJurusan
            })
            .ToListAsync();
}