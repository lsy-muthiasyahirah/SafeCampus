
using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models;

public class RujukanViewModel
{
    [Required]
    public int IdPengaduan { get; set; }

    [Required(ErrorMessage = "Nama instansi wajib diisi.")]
    [StringLength(150)]
    public string NamaInstansi { get; set; } = string.Empty;

    [StringLength(100)]
    public string JenisLayanan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alasan rujukan wajib diisi.")]
    public string Alasan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tanggal rujukan wajib diisi.")]
    [DataType(DataType.Date)]
    public DateTime TanggalRujukan { get; set; } = DateTime.Today;

    public string? Keterangan { get; set; }

    // Informasi pengaduan untuk ditampilkan pada form
    public string? NamaPelapor { get; set; }

    public string? NamaKategori { get; set; }
}
