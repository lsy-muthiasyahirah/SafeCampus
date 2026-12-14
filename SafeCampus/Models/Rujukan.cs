
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeCampus.Models;

[Table("rujukan")]
public class Rujukan
{
    [Key, Column("id_rujukan")]
    public int IdRujukan { get; set; }

    [Column("id_pengaduan")]
    public int IdPengaduan { get; set; }

    [ForeignKey(nameof(IdPengaduan))]
    public Pengaduan? Pengaduan { get; set; }

    [Column("id_admin")]
    public int IdAdmin { get; set; }

    [ForeignKey(nameof(IdAdmin))]
    public User? Admin { get; set; }

    [Column("nama_instansi"), MaxLength(150), Required]
    public string NamaInstansi { get; set; } = string.Empty;

    [Column("jenis_layanan"), MaxLength(100)]
    public string JenisLayanan { get; set; } = string.Empty;

    [Column("alasan", TypeName = "text"), Required]
    public string Alasan { get; set; } = string.Empty;

    [Column("tanggal_rujukan", TypeName = "date")]
    public DateTime TanggalRujukan { get; set; } = DateTime.Today;

    [Column("keterangan", TypeName = "text")]
    public string? Keterangan { get; set; }
}
