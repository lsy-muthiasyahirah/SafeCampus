using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeCampus.Models;

[Table("users")]
public class User
{
    [Key, Column("id_user")]
    public int IdUser { get; set; }

    [Column("nama"), MaxLength(100), Required]
    public string Nama { get; set; } = string.Empty;

    // NPM (untuk mahasiswa) atau username petugas (untuk verifikator & kemahasiswaan)
    [Column("npm"), MaxLength(20)]
    public string Npm { get; set; } = string.Empty;

    [Column("email"), MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Column("password"), MaxLength(255), Required]
    public string Password { get; set; } = string.Empty;

    // "mahasiswa", "verifikator", atau "kemahasiswaan"
    [Column("role"), MaxLength(20)]
    public string Role { get; set; } = RolePengguna.Mahasiswa;

    // FK ke Jurusan (nullable — verifikator & kemahasiswaan tidak perlu jurusan)
    [Column("jurusan_id")]
    public int? JurusanId { get; set; }

    [ForeignKey(nameof(JurusanId))]
    public Jurusan? Jurusan { get; set; }

    // Navigasi balik khusus pengaduan yang dilaporkan oleh user ini
    public List<Pengaduan> Pengaduan { get; set; } = new();

    // Helper role (tidak dipetakan ke kolom DB)
    [NotMapped]
    public bool IsMahasiswa => Role.Equals(RolePengguna.Mahasiswa, StringComparison.OrdinalIgnoreCase);

    [NotMapped]
    public bool IsVerifikator => Role.Equals(RolePengguna.Verifikator, StringComparison.OrdinalIgnoreCase);

    [NotMapped]
    public bool IsKemahasiswaan => Role.Equals(RolePengguna.Kemahasiswaan, StringComparison.OrdinalIgnoreCase);

    [NotMapped]
    public bool IsPetugas => IsVerifikator || IsKemahasiswaan;
}