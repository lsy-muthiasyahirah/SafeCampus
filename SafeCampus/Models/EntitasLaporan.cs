using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeCampus.Models;


public abstract class EntitasLaporan
{
    [Column("tanggal_pengaduan")]
    public DateTime TanggalPengaduan { get; set; } = DateTime.Now;

    [Column("lokasi_kejadian"), MaxLength(255)]
    public string LokasiKejadian { get; set; } = string.Empty;

    [Column("deskripsi", TypeName = "text")]
    public string Deskripsi { get; set; } = string.Empty;

    public abstract string BuatRingkasanLaporan();

    public virtual bool ApakahLaporanBaru()
        => (DateTime.Now - TanggalPengaduan).TotalHours <= 24;
}
