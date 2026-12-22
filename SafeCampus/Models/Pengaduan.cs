using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeCampus.Models;

[Table("pengaduan")]
public class Pengaduan : EntitasLaporan
{
    [Key, Column("id_pengaduan")]
    public int IdPengaduan { get; set; }

    [Column("id_pelapor")]
    public int IdPelapor { get; set; }

    [ForeignKey(nameof(IdPelapor))]
    public User? Pelapor { get; set; }

    [Column("id_kategori")]
    public int IdKategori { get; set; }

    [ForeignKey(nameof(IdKategori))]
    public Kategori? Kategori { get; set; }

    [Column("nama_korban"), MaxLength(100)]
    public string NamaKorban { get; set; } = string.Empty;

    [Column("npm_korban"), MaxLength(20)]
    public string NpmKorban { get; set; } = string.Empty;

    [Column("tanggal_kejadian", TypeName = "date")]
    public DateTime TanggalKejadian { get; set; }

    // ===== Informasi Pelaku =====
    [Column("mengenal_pelaku")]
    public bool MengenalPelaku { get; set; } = false;

    [Column("asal_pelaku")]
    public AsalPelaku AsalPelaku { get; set; } = AsalPelaku.TidakDiketahui;

    [Column("nama_pelaku"), MaxLength(100)]
    public string? NamaPelaku { get; set; }

    [Column("jurusan_pelaku"), MaxLength(100)]
    public string? JurusanPelaku { get; set; }

    [Column("keterangan_pelaku", TypeName = "text")]
    public string? KeteranganPelaku { get; set; }

    // ENCAPSULATION: status tidak bisa diubah sembarangan dari luar class.
    [Column("status")]
    public StatusLaporan Status { get; private set; } = StatusLaporan.MenungguValidasi;

    // ===== Kolom Aktor 2: Verifikator =====
    [Column("id_verifikator")]
    public int? IdVerifikator { get; set; }

    [ForeignKey(nameof(IdVerifikator))]
    public User? Verifikator { get; set; }

    [Column("catatan_verifikator", TypeName = "text")]
    public string? CatatanVerifikator { get; set; }

    [Column("alasan_penolakan", TypeName = "text")]
    public string? AlasanPenolakan { get; set; }

    [Column("batas_waktu_balasan")]
    public DateTime? BatasWaktuBalasan { get; set; }

    [Column("tanggal_verifikasi")]
    public DateTime? TanggalVerifikasi { get; set; }

    // ===== Kolom Aktor 3: Kemahasiswaan (Tindak Lanjut & Pendampingan) =====
    [Column("id_kemahasiswaan")]
    public int? IdKemahasiswaan { get; set; }

    [ForeignKey(nameof(IdKemahasiswaan))]
    public User? Kemahasiswaan { get; set; }

    [Column("jenis_penanganan")]
    public JenisPenanganan? JenisPenanganan { get; set; }

    [Column("ringkasan_penyelesaian", TypeName = "text")]
    public string? RingkasanPenyelesaian { get; set; }

    [Column("tanggal_selesai")]
    public DateTime? TanggalSelesai { get; set; }

    // Navigasi
    public List<BuktiPengaduan> DaftarBukti { get; set; } = new();
    public List<Tanggapan> DaftarTanggapan { get; set; } = new();
    public List<RiwayatStatus> DaftarRiwayat { get; set; } = new();
    public List<Notifikasi> DaftarNotifikasi { get; set; } = new();
    public List<CatatanTindakLanjut> DaftarCatatanTindakLanjut { get; set; } = new();
    public List<Rujukan> DaftarRujukan { get; set; } = new();
    public List<CatatanPendampingan> DaftarCatatanPendampingan { get; set; } = new();

    // ===== Method Domain (State Machine) =====
    public void UbahStatus(StatusLaporan statusBaru) => Status = statusBaru;

    // Aktor 2: Verifikasi (Valid / ButuhInformasi / Ditolak)
    public void TetapkanHasilVerifikasi(
        int idVerifikator,
        StatusLaporan statusBaru,
        string? catatanVerifikator = null,
        string? alasanPenolakan = null,
        DateTime? batasWaktuBalasan = null)
    {
        IdVerifikator = idVerifikator;
        Status = statusBaru;
        TanggalVerifikasi = DateTime.Now;
        CatatanVerifikator = catatanVerifikator;
        AlasanPenolakan = statusBaru == StatusLaporan.Ditolak ? alasanPenolakan : null;
        BatasWaktuBalasan = statusBaru == StatusLaporan.ButuhInformasi ? batasWaktuBalasan : null;
    }

    // Aktor 3: Asesmen & Klaim Penanganan (Valid -> Diproses)
    public void MulaiDitangani(int idKemahasiswaan, JenisPenanganan jenisPenanganan)
    {
        IdKemahasiswaan = idKemahasiswaan;
        JenisPenanganan = jenisPenanganan;
        Status = StatusLaporan.Diproses;
    }

    // Aktor 3: Penyelesaian & Penutupan Kasus (Diproses -> Selesai)
    public void SelesaikanKasus(string ringkasanPenyelesaian)
    {
        RingkasanPenyelesaian = ringkasanPenyelesaian;
        TanggalSelesai = DateTime.Now;
        Status = StatusLaporan.Selesai;
    }

    public bool DimilikiOleh(int idUser) => IdPelapor == idUser;

    // Overload lama tetap dipertahankan untuk kompatibilitas
    public bool BisaDilihatOleh(int idUser, bool isAdmin) => isAdmin || DimilikiOleh(idUser);

    // Aturan akses 3 Aktor:
    // - Mahasiswa: hanya milik sendiri
    // - Verifikator: semua laporan
    // - Kemahasiswaan: hanya laporan yang sudah lolos verifikasi (Valid, Diproses, Selesai)
    public bool BisaDilihatOleh(int idUser, string role)
    {
        if (role.Equals(RolePengguna.Verifikator, StringComparison.OrdinalIgnoreCase))
            return true;

        if (role.Equals(RolePengguna.Kemahasiswaan, StringComparison.OrdinalIgnoreCase))
            return Status is StatusLaporan.Valid or StatusLaporan.Diproses or StatusLaporan.Selesai;

        return DimilikiOleh(idUser);
    }

    public bool SudahKedaluwarsa()
        => Status == StatusLaporan.ButuhInformasi
           && BatasWaktuBalasan.HasValue
           && BatasWaktuBalasan.Value < DateTime.Now;

    // Implementasi abstract method dari EntitasLaporan
    public override string BuatRingkasanLaporan()
        => $"[Pengaduan #{IdPengaduan}] {LokasiKejadian} ({TanggalKejadian:dd/MM/yyyy}) - Status: {Status.Label()}";
}