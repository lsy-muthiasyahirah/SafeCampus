
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeCampus.Models;

[Table("catatan_tindak_lanjut")]
public class CatatanTindakLanjut
{
    [Key, Column("id_catatan")]
    public int IdCatatan { get; set; }

    [Column("id_pengaduan")]
    public int IdPengaduan { get; set; }

    [ForeignKey(nameof(IdPengaduan))]
    public Pengaduan? Pengaduan { get; set; }

    [Column("id_admin")]
    public int IdAdmin { get; set; }

    [ForeignKey(nameof(IdAdmin))]
    public User? Admin { get; set; }

    [Column("tindakan", TypeName = "text"), Required]
    public string Tindakan { get; set; } = string.Empty;

    [Column("hasil", TypeName = "text"), Required]
    public string Hasil { get; set; } = string.Empty;

    [Column("tanggal_tindakan")]
    public DateTime TanggalTindakan { get; set; } = DateTime.Now;
}
