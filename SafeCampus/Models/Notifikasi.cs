
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeCampus.Models
{
    [Table("notifikasi")]
    public class Notifikasi
    {
        [Key]
        [Column("id_notifikasi")]
        public int IdNotifikasi { get; set; }

        [Column("id_user")]
        public int IdUser { get; set; }

        [Column("id_pengaduan")]
        public int IdPengaduan { get; set; }

        [Column("pesan")]
        public string Pesan { get; set; } = string.Empty;

        [Column("tanggal_notifikasi")]
        public DateTime TanggalNotifikasi { get; set; }

        [Column("sudah_dibaca")]
        public bool SudahDibaca { get; set; }
    }
}
