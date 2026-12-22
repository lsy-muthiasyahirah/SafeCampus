using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models;

// ===== ViewModel Login =====
public class LoginViewModel
{
    [Required(ErrorMessage = "Username / NPM harus diisi")]
    [Display(Name = "Username / NPM")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password harus diisi")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;
}

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Username / NPM wajib diisi")]
    [Display(Name = "Username / NPM")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email terdaftar wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [Display(Name = "Email Terdaftar")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kata sandi baru wajib diisi")]
    [MinLength(6, ErrorMessage = "Kata sandi minimal 6 karakter")]
    [DataType(DataType.Password)]
    [Display(Name = "Kata Sandi Baru")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi kata sandi wajib diisi")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Konfirmasi kata sandi tidak sama")]
    [Display(Name = "Konfirmasi Kata Sandi Baru")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

// ===== ViewModel Kelola Akun Mahasiswa (Aktor 3: Kemahasiswaan) =====
public class MahasiswaItem
{
    public int IdUser { get; set; }
    public string Nama { get; set; } = string.Empty;
    public string Npm { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NamaJurusan { get; set; } = "-";
    public int JumlahPengaduan { get; set; }
}

public class KelolaMahasiswaViewModel
{
    public List<MahasiswaItem> Items { get; set; } = new();
    public string? KataKunci { get; set; }
    public int? FilterJurusanId { get; set; }
    public List<SelectListItem> DaftarJurusan { get; set; } = new();
}

public class TambahMahasiswaViewModel
{
    [Required(ErrorMessage = "Nama lengkap wajib diisi")]
    [MaxLength(100)]
    [Display(Name = "Nama Lengkap")]
    public string Nama { get; set; } = string.Empty;

    [Required(ErrorMessage = "NPM wajib diisi")]
    [MaxLength(20)]
    [Display(Name = "NPM")]
    public string Npm { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [MaxLength(100)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jurusan wajib dipilih")]
    [Display(Name = "Jurusan")]
    public int JurusanId { get; set; }

    [Required(ErrorMessage = "Password awal wajib diisi")]
    [MinLength(6, ErrorMessage = "Password minimal 6 karakter")]
    [DataType(DataType.Password)]
    [Display(Name = "Password Awal")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password wajib diisi")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Password dan konfirmasi tidak cocok")]
    [Display(Name = "Konfirmasi Password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public List<SelectListItem> JurusanOptions { get; set; } = new();
}

// ===== ViewModel Buat Pengaduan =====
public class BuatPengaduanViewModel
{
    public string NamaPelapor { get; set; } = string.Empty;
    public string NpmPelapor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori wajib dipilih")]
    [Display(Name = "Kategori Pengaduan")]
    public int? IdKategori { get; set; }

    [Display(Name = "Saya adalah korban")]
    public bool SayaKorban { get; set; }

    [Required(ErrorMessage = "Nama korban wajib diisi")]
    [MaxLength(100)]
    [Display(Name = "Nama Korban")]
    public string NamaKorban { get; set; } = string.Empty;

    [Required(ErrorMessage = "NPM korban wajib diisi")]
    [MaxLength(20)]
    [Display(Name = "NPM Korban")]
    public string NpmKorban { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tanggal kejadian wajib diisi")]
    [Display(Name = "Tanggal Kejadian")]
    public DateTime? TanggalKejadian { get; set; }

    [Required(ErrorMessage = "Lokasi kejadian wajib diisi")]
    [MaxLength(255)]
    [Display(Name = "Lokasi Kejadian")]
    public string LokasiKejadian { get; set; } = string.Empty;

    // ===== Pertanyaan Informasi Pelaku =====
    [Display(Name = "Apakah korban / pelapor mengenal pelaku?")]
    public bool MengenalPelaku { get; set; } = false;

    [Required(ErrorMessage = "Status / asal pelaku wajib dipilih")]
    [Display(Name = "Status / Keterkaitan Pelaku dengan Kampus")]
    public AsalPelaku AsalPelaku { get; set; } = AsalPelaku.TidakDiketahui;

    [MaxLength(100)]
    [Display(Name = "Nama Pelaku (jika mengetahui)")]
    public string? NamaPelaku { get; set; }

    [MaxLength(100)]
    [Display(Name = "Jurusan Pelaku (jika mengetahui)")]
    public string? JurusanPelaku { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Ciri-ciri / Keterangan Tambahan Pelaku (opsional)")]
    public string? KeteranganPelaku { get; set; }

    [Required(ErrorMessage = "Deskripsi wajib diisi")]
    [MinLength(20, ErrorMessage = "Deskripsi minimal 20 karakter")]
    [Display(Name = "Kronologi / Deskripsi")]
    public string Deskripsi { get; set; } = string.Empty;

    [Display(Name = "Bukti Pendukung")]
    public List<IFormFile>? Bukti { get; set; }

    public List<SelectListItem> DaftarKategori { get; set; } = new();
    public List<SelectListItem> DaftarJurusan { get; set; } = new();
}

// ===== ViewModel Riwayat & Dashboard Mahasiswa (Aktor 1) =====
public class RiwayatItem
{
    public int IdPengaduan { get; set; }
    public string NamaKategori { get; set; } = string.Empty;
    public string LokasiKejadian { get; set; } = string.Empty;
    public DateTime TanggalKejadian { get; set; }
    public DateTime TanggalPengaduan { get; set; }
    public StatusLaporan Status { get; set; }
    public int JumlahBukti { get; set; }
}

public class RiwayatPengaduanViewModel : PagedResult<RiwayatItem>
{
    public string FilterTab { get; set; } = "semua";
}

public class MahasiswaDashboardViewModel
{
    public int JumlahTotal { get; set; }
    public int JumlahValidasi { get; set; }
    public int JumlahProses { get; set; }
    public int JumlahSelesai { get; set; }
    public string TabAktif { get; set; } = "semua";
    public List<DashboardLaporanItem> Laporan { get; set; } = new();
    public DashboardLaporanItem? LaporanTerpilih { get; set; }
}

public class DashboardLaporanItem
{
    public int IdPengaduan { get; set; }
    public string NamaKategori { get; set; } = string.Empty;
    public string LokasiKejadian { get; set; } = string.Empty;
    public DateTime TanggalKejadian { get; set; }
    public DateTime TanggalPengaduan { get; set; }
    public string Deskripsi { get; set; } = string.Empty;
    public StatusLaporan Status { get; set; }
    public List<DashboardBuktiItem> Bukti { get; set; } = new();
}

public class DashboardBuktiItem
{
    public int IdBukti { get; set; }
    public string NamaFile { get; set; } = string.Empty;
}

// ===== ViewModel Dashboard Verifikator (Aktor 2) =====
public class AdminDashboardItem
{
    public int IdPengaduan { get; set; }
    public string NamaPelapor { get; set; } = string.Empty;
    public string NamaKategori { get; set; } = string.Empty;
    public string LokasiKejadian { get; set; } = string.Empty;
    public DateTime TanggalPengaduan { get; set; }
    public StatusLaporan Status { get; set; }
    public int JumlahTanggapan { get; set; }
}

public class AdminDashboardViewModel
{
    public List<AdminDashboardItem> Items { get; set; } = new();
    public StatusLaporan? FilterStatus { get; set; }
    public int Halaman { get; set; } = 1;
    public int TotalHalaman { get; set; } = 1;
    public int TotalData { get; set; }

    // Statistik cepat
    public int JumlahMenunggu { get; set; }
    public int JumlahButuhInfo { get; set; }
    public int JumlahValid { get; set; }
    public int JumlahDiproses { get; set; }
    public int JumlahSelesai { get; set; }
    public int JumlahDitolak { get; set; }
    public int JumlahTotal { get; set; }
}

// ===== ViewModel Kategori (Verifikator) =====
public class AdminKategoriItem
{
    public int IdKategori { get; set; }
    public string NamaKategori { get; set; } = string.Empty;
    public string? Deskripsi { get; set; }
    public int JumlahPengaduan { get; set; }
}

public class AdminKategoriViewModel
{
    public List<AdminKategoriItem> DaftarKategori { get; set; } = new();

    [Required(ErrorMessage = "Nama kategori wajib diisi")]
    [MaxLength(100)]
    [Display(Name = "Nama Kategori")]
    public string NamaKategoriBaru { get; set; } = string.Empty;

    [Display(Name = "Deskripsi")]
    public string? DeskripsiBaru { get; set; }
}

// ===== ViewModel Keputusan Verifikator (Aktor 2) =====
public class VerifikasiKeputusanViewModel
{
    [Required]
    public int IdPengaduan { get; set; }

    // Nilai yang diizinkan: Valid, ButuhInformasi, atau Ditolak
    [Required(ErrorMessage = "Keputusan verifikasi wajib dipilih")]
    public StatusLaporan Keputusan { get; set; }

    [Display(Name = "Catatan Verifikator / Disposisi")]
    public string? CatatanVerifikator { get; set; }

    [Display(Name = "Alasan Penolakan")]
    public string? AlasanPenolakan { get; set; }

    [Display(Name = "Batas Waktu Balasan (Khusus Butuh Informasi)")]
    [DataType(DataType.DateTime)]
    public DateTime? BatasWaktuBalasan { get; set; }
}

// ===== ViewModel Dashboard Kemahasiswaan (Aktor 3) =====
public class KemahasiswaanDashboardItem
{
    public int IdPengaduan { get; set; }
    public string NamaPelapor { get; set; } = string.Empty;
    public string NamaKorban { get; set; } = string.Empty;
    public string NamaKategori { get; set; } = string.Empty;
    public string LokasiKejadian { get; set; } = string.Empty;
    public DateTime TanggalPengaduan { get; set; }
    public DateTime? TanggalVerifikasi { get; set; }
    public StatusLaporan Status { get; set; }
    public JenisPenanganan? JenisPenanganan { get; set; }
    public string? NamaKemahasiswaan { get; set; }
    public int JumlahTanggapan { get; set; }
}

public class KemahasiswaanDashboardViewModel
{
    public List<KemahasiswaanDashboardItem> Items { get; set; } = new();
    public StatusLaporan? FilterStatus { get; set; }
    public int? FilterKategoriId { get; set; }
    public List<SelectListItem> DaftarKategori { get; set; } = new();
    public int Halaman { get; set; } = 1;
    public int TotalHalaman { get; set; } = 1;
    public int TotalData { get; set; }

    // Statistik cepat Aktor 3
    public int JumlahAntreanValid { get; set; }
    public int JumlahDiproses { get; set; }
    public int JumlahSelesai { get; set; }
}

// ===== ViewModel Aksi Aktor 3 (Klaim, Log Progres, Penutupan) =====
public class MulaiTanganiViewModel
{
    [Required]
    public int IdPengaduan { get; set; }

    [Required(ErrorMessage = "Jenis layanan penanganan wajib dipilih")]
    [Display(Name = "Jenis Penanganan")]
    public JenisPenanganan JenisPenanganan { get; set; }

    [Display(Name = "Catatan Awal Penanganan (Opsional)")]
    public string? CatatanAwal { get; set; }
}

public class TambahLogProgresViewModel
{
    [Required]
    public int IdPengaduan { get; set; }

    [Required(ErrorMessage = "Keterangan progres wajib diisi")]
    [MinLength(5, ErrorMessage = "Keterangan progres minimal 5 karakter")]
    [Display(Name = "Catatan Progres Tindak Lanjut")]
    public string Keterangan { get; set; } = string.Empty;
}

public class SelesaikanKasusViewModel
{
    [Required]
    public int IdPengaduan { get; set; }

    [Required(ErrorMessage = "Ringkasan hasil penanganan wajib diisi sebelum menutup kasus")]
    [MinLength(10, ErrorMessage = "Ringkasan hasil minimal 10 karakter")]
    [Display(Name = "Ringkasan Hasil Penanganan")]
    public string RingkasanPenyelesaian { get; set; } = string.Empty;
}

// ===== ViewModel Tanggapan & Ruang Pendampingan =====
public class KirimTanggapanViewModel
{
    [Required]
    public int IdPengaduan { get; set; }

    // "Verifikasi" (saat ButuhInformasi) atau "Pendampingan" (saat Diproses)
    public string Konteks { get; set; } = "Verifikasi";

    [Required(ErrorMessage = "Isi tanggapan tidak boleh kosong")]
    [MinLength(5, ErrorMessage = "Tanggapan terlalu pendek")]
    [MaxLength(2000)]
    [Display(Name = "Isi Tanggapan")]
    public string IsiTanggapan { get; set; } = string.Empty;

    // Opsional: dipakai Mahasiswa saat melengkapi bukti tambahan pada status ButuhInformasi
    [Display(Name = "Lampiran Bukti Tambahan (Opsional)")]
    public List<IFormFile>? BuktiTambahan { get; set; }
}

// ===== ViewModel Landing Page =====
public class LandingPageViewModel
{
    public List<Kategori> DaftarKategori { get; set; } = new();
    public int TotalLaporan { get; set; }
    public int LaporanSelesai { get; set; }
}