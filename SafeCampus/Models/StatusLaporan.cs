namespace SafeCampus.Models;

// Konstanta role agar konsisten di seluruh Controller, View, dan Session
public static class RolePengguna
{
    public const string Mahasiswa = "mahasiswa";     // Aktor 1: Mahasiswa (Pelapor)
    public const string Verifikator = "verifikator";   // Aktor 2: Verifikator
    public const string Kemahasiswaan = "kemahasiswaan"; // Aktor 3: Kemahasiswaan (Tindak Lanjut & Pendampingan)
}

// Daftar status HARUS sama dengan yang ada di flowchart. Urutan jangan diubah (disimpan sebagai int di DB).
public enum StatusLaporan
{
    MenungguValidasi,
    Valid,
    ButuhInformasi,
    Diproses,
    Selesai,
    Ditolak
}

// Pilihan jenis layanan saat Aktor 3 mengklaim kasus (Valid -> Diproses)
public enum JenisPenanganan
{
    Pendampingan,
    TindakLanjut,
    Keduanya
}

// Status / keterkaitan pelaku dengan lingkungan kampus
public enum AsalPelaku
{
    TidakDiketahui,
    Mahasiswa,
    Dosen,
    Tendik,
    LuarKampus
}

public static class StatusLaporanExtensions
{
    public static string Label(this StatusLaporan s) => s switch
    {
        StatusLaporan.MenungguValidasi => "Menunggu Validasi",
        StatusLaporan.Valid => "Valid",
        StatusLaporan.ButuhInformasi => "Butuh Informasi Tambahan",
        StatusLaporan.Diproses => "Sedang Diproses",
        StatusLaporan.Selesai => "Selesai",
        StatusLaporan.Ditolak => "Ditolak",
        _ => s.ToString()
    };

    public static string Label(this JenisPenanganan j) => j switch
    {
        JenisPenanganan.Pendampingan => "Pendampingan (Psikologis / Akademik / Keamanan)",
        JenisPenanganan.TindakLanjut => "Tindak Lanjut / Investigasi",
        JenisPenanganan.Keduanya => "Pendampingan & Tindak Lanjut",
        _ => j.ToString()
    };

    public static string Label(this AsalPelaku a) => a switch
    {
        AsalPelaku.Mahasiswa => "Mahasiswa Kampus",
        AsalPelaku.Dosen => "Dosen",
        AsalPelaku.Tendik => "Staf / Tenaga Kependidikan",
        AsalPelaku.LuarKampus => "Bukan Bagian dari Kampus (Pihak Eksternal)",
        AsalPelaku.TidakDiketahui => "Tidak Diketahui",
        _ => a.ToString()
    };

    // Dipakai di view untuk memilih warna badge (lihat safecampus.css)
    public static string CssClass(this StatusLaporan s)
        => "sc-badge sc-badge-" + s.ToString().ToLower();

    // Dipakai di view Admin / Petugas (lihat admin.css)
    public static string AdminCssClass(this StatusLaporan s) => s switch
    {
        StatusLaporan.MenungguValidasi => "status waiting",
        StatusLaporan.ButuhInformasi => "status info",
        StatusLaporan.Valid => "status valid",
        StatusLaporan.Diproses => "status process",
        StatusLaporan.Selesai => "status completed",
        StatusLaporan.Ditolak => "status rejected",
        _ => "status waiting"
    };
}