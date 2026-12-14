
using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models;

public class CatatanPendampinganViewModel
{
    [Required]
    public int IdPengaduan { get; set; }

    [Required(ErrorMessage = "Jenis pendampingan wajib diisi.")]
    [StringLength(100)]
    public string JenisPendampingan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi pendampingan wajib diisi.")]
    public string Deskripsi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hasil pendampingan wajib diisi.")]
    public string Hasil { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tanggal pendampingan wajib diisi.")]
    [DataType(DataType.Date)]
    public DateTime TanggalPendampingan { get; set; } = DateTime.Today;

    // Informasi pengaduan untuk ditampilkan pada form
    public string? NamaPelapor { get; set; }

    public string? NamaKategori { get; set; }
}
