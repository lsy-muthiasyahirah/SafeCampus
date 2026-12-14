
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeCampus.Models;

[Table("catatan_pendampingan")]
public class CatatanPendampingan
{
    [Key, Column("id_catatan_pendampingan")]
    public int IdCatatanPendampingan { get; set; }

    [Column("id_pengaduan")]
    public int IdPengaduan { get; set; }

    [ForeignKey(nameof(IdPengaduan))]
    public Pengaduan? Pengaduan { get; set; }

    [Column("id_admin")]
    public int IdAdmin { get; set; }

    [ForeignKey(nameof(IdAdmin))]
    public User? Admin { get; set; }

    [Column("jenis_pendampingan"), MaxLength(100), Required]
    public string JenisPendampingan { get; set; } = string.Empty;

    [Column("deskripsi", TypeName = "text"), Required]
    public string Deskripsi { get; set; } = string.Empty;

    [Column("hasil", TypeName = "text"), Required]
    public string Hasil { get; set; } = string.Empty;

    [Column("tanggal_pendampingan", TypeName = "date")]
    public DateTime TanggalPendampingan { get; set; } = DateTime.Today;
}
