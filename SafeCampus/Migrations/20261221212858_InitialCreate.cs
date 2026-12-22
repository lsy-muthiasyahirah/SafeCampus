using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SafeCampus.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "jurusan",
                columns: table => new
                {
                    id_jurusan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nama_jurusan = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jurusan", x => x.id_jurusan);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kategori",
                columns: table => new
                {
                    id_kategori = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nama_kategori = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deskripsi = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kategori", x => x.id_kategori);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id_user = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nama = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    npm = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    password = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jurusan_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id_user);
                    table.ForeignKey(
                        name: "FK_users_jurusan_jurusan_id",
                        column: x => x.jurusan_id,
                        principalTable: "jurusan",
                        principalColumn: "id_jurusan");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pengaduan",
                columns: table => new
                {
                    id_pengaduan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_pelapor = table.Column<int>(type: "int", nullable: false),
                    id_kategori = table.Column<int>(type: "int", nullable: false),
                    nama_korban = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    npm_korban = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_kejadian = table.Column<DateTime>(type: "date", nullable: false),
                    status = table.Column<int>(type: "int", nullable: false),
                    id_verifikator = table.Column<int>(type: "int", nullable: true),
                    catatan_verifikator = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alasan_penolakan = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    batas_waktu_balasan = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    tanggal_verifikasi = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_kemahasiswaan = table.Column<int>(type: "int", nullable: true),
                    jenis_penanganan = table.Column<int>(type: "int", nullable: true),
                    ringkasan_penyelesaian = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_selesai = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    tanggal_pengaduan = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    lokasi_kejadian = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deskripsi = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pengaduan", x => x.id_pengaduan);
                    table.ForeignKey(
                        name: "FK_pengaduan_kategori_id_kategori",
                        column: x => x.id_kategori,
                        principalTable: "kategori",
                        principalColumn: "id_kategori",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pengaduan_users_id_kemahasiswaan",
                        column: x => x.id_kemahasiswaan,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_pengaduan_users_id_pelapor",
                        column: x => x.id_pelapor,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pengaduan_users_id_verifikator",
                        column: x => x.id_verifikator,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "bukti_pengaduan",
                columns: table => new
                {
                    id_bukti = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_pengaduan = table.Column<int>(type: "int", nullable: false),
                    nama_file = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    path_file = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bukti_pengaduan", x => x.id_bukti);
                    table.ForeignKey(
                        name: "FK_bukti_pengaduan_pengaduan_id_pengaduan",
                        column: x => x.id_pengaduan,
                        principalTable: "pengaduan",
                        principalColumn: "id_pengaduan",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "catatan_pendampingan",
                columns: table => new
                {
                    id_catatan_pendampingan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_pengaduan = table.Column<int>(type: "int", nullable: false),
                    id_admin = table.Column<int>(type: "int", nullable: false),
                    jenis_pendampingan = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deskripsi = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hasil = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_pendampingan = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_catatan_pendampingan", x => x.id_catatan_pendampingan);
                    table.ForeignKey(
                        name: "FK_catatan_pendampingan_pengaduan_id_pengaduan",
                        column: x => x.id_pengaduan,
                        principalTable: "pengaduan",
                        principalColumn: "id_pengaduan",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_catatan_pendampingan_users_id_admin",
                        column: x => x.id_admin,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "catatan_tindak_lanjut",
                columns: table => new
                {
                    id_catatan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_pengaduan = table.Column<int>(type: "int", nullable: false),
                    id_admin = table.Column<int>(type: "int", nullable: false),
                    tindakan = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hasil = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_tindakan = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_catatan_tindak_lanjut", x => x.id_catatan);
                    table.ForeignKey(
                        name: "FK_catatan_tindak_lanjut_pengaduan_id_pengaduan",
                        column: x => x.id_pengaduan,
                        principalTable: "pengaduan",
                        principalColumn: "id_pengaduan",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_catatan_tindak_lanjut_users_id_admin",
                        column: x => x.id_admin,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "notifikasi",
                columns: table => new
                {
                    id_notifikasi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_user = table.Column<int>(type: "int", nullable: false),
                    id_pengaduan = table.Column<int>(type: "int", nullable: false),
                    pesan = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_notifikasi = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    sudah_dibaca = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifikasi", x => x.id_notifikasi);
                    table.ForeignKey(
                        name: "FK_notifikasi_pengaduan_id_pengaduan",
                        column: x => x.id_pengaduan,
                        principalTable: "pengaduan",
                        principalColumn: "id_pengaduan",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_notifikasi_users_id_user",
                        column: x => x.id_user,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "riwayat_status",
                columns: table => new
                {
                    id_riwayat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_pengaduan = table.Column<int>(type: "int", nullable: false),
                    status_sebelumnya = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status_sesudahnya = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    diubah_oleh = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_perubahan = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_riwayat_status", x => x.id_riwayat);
                    table.ForeignKey(
                        name: "FK_riwayat_status_pengaduan_id_pengaduan",
                        column: x => x.id_pengaduan,
                        principalTable: "pengaduan",
                        principalColumn: "id_pengaduan",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "rujukan",
                columns: table => new
                {
                    id_rujukan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_pengaduan = table.Column<int>(type: "int", nullable: false),
                    id_admin = table.Column<int>(type: "int", nullable: false),
                    nama_instansi = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jenis_layanan = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alasan = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_rujukan = table.Column<DateTime>(type: "date", nullable: false),
                    keterangan = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rujukan", x => x.id_rujukan);
                    table.ForeignKey(
                        name: "FK_rujukan_pengaduan_id_pengaduan",
                        column: x => x.id_pengaduan,
                        principalTable: "pengaduan",
                        principalColumn: "id_pengaduan",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rujukan_users_id_admin",
                        column: x => x.id_admin,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tanggapan",
                columns: table => new
                {
                    id_tanggapan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_pengaduan = table.Column<int>(type: "int", nullable: false),
                    id_user = table.Column<int>(type: "int", nullable: false),
                    pengirim = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    konteks = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    isi_tanggapan = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_tanggapan = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tanggapan", x => x.id_tanggapan);
                    table.ForeignKey(
                        name: "FK_tanggapan_pengaduan_id_pengaduan",
                        column: x => x.id_pengaduan,
                        principalTable: "pengaduan",
                        principalColumn: "id_pengaduan",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tanggapan_users_id_user",
                        column: x => x.id_user,
                        principalTable: "users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "jurusan",
                columns: new[] { "id_jurusan", "nama_jurusan" },
                values: new object[,]
                {
                    { 1, "Teknik Informatika" },
                    { 2, "Sains Data" },
                    { 3, "Manajemen Bisnis" },
                    { 4, "Manajemen Logistik" },
                    { 5, "Akuntansi" },
                    { 6, "Logistik Bisnis" },
                    { 7, "Manajemen Rekayasa" },
                    { 8, "Administrasi Logistik" },
                    { 9, "Bisnis Digital" },
                    { 10, "Manajemen Transportasi" },
                    { 11, "Manajemen" }
                });

            migrationBuilder.InsertData(
                table: "kategori",
                columns: new[] { "id_kategori", "deskripsi", "nama_kategori" },
                values: new object[,]
                {
                    { 1, "Tindakan mengintimidasi, mengejek, atau menyakiti secara berulang.", "Bullying / Perundungan" },
                    { 2, "Pelecehan atau kekerasan yang bersifat seksual.", "Kekerasan Seksual" },
                    { 3, "Perlakuan tidak adil berdasarkan suku, agama, gender, atau lainnya.", "Diskriminasi" },
                    { 4, "Kecurangan, plagiarisme, atau pelanggaran aturan akademik lainnya.", "Pelanggaran Akademik" },
                    { 5, "Pengaduan yang tidak termasuk kategori di atas.", "Lainnya" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id_user", "email", "jurusan_id", "nama", "npm", "password", "role" },
                values: new object[,]
                {
                    { 1, "verifikator@safecampus.ac.id", null, "Verifikator SafeCampus", "verifikator", "Verifikator@123", "verifikator" },
                    { 2, "kemahasiswaan@safecampus.ac.id", null, "Kemahasiswaan SafeCampus", "kemahasiswaan", "Kemahasiswaan@123", "kemahasiswaan" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_bukti_pengaduan_id_pengaduan",
                table: "bukti_pengaduan",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_catatan_pendampingan_id_admin",
                table: "catatan_pendampingan",
                column: "id_admin");

            migrationBuilder.CreateIndex(
                name: "IX_catatan_pendampingan_id_pengaduan",
                table: "catatan_pendampingan",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_catatan_tindak_lanjut_id_admin",
                table: "catatan_tindak_lanjut",
                column: "id_admin");

            migrationBuilder.CreateIndex(
                name: "IX_catatan_tindak_lanjut_id_pengaduan",
                table: "catatan_tindak_lanjut",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_notifikasi_id_pengaduan",
                table: "notifikasi",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_notifikasi_id_user",
                table: "notifikasi",
                column: "id_user");

            migrationBuilder.CreateIndex(
                name: "IX_pengaduan_id_kategori",
                table: "pengaduan",
                column: "id_kategori");

            migrationBuilder.CreateIndex(
                name: "IX_pengaduan_id_kemahasiswaan",
                table: "pengaduan",
                column: "id_kemahasiswaan");

            migrationBuilder.CreateIndex(
                name: "IX_pengaduan_id_pelapor",
                table: "pengaduan",
                column: "id_pelapor");

            migrationBuilder.CreateIndex(
                name: "IX_pengaduan_id_verifikator",
                table: "pengaduan",
                column: "id_verifikator");

            migrationBuilder.CreateIndex(
                name: "IX_riwayat_status_id_pengaduan",
                table: "riwayat_status",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_rujukan_id_admin",
                table: "rujukan",
                column: "id_admin");

            migrationBuilder.CreateIndex(
                name: "IX_rujukan_id_pengaduan",
                table: "rujukan",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_tanggapan_id_pengaduan",
                table: "tanggapan",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_tanggapan_id_user",
                table: "tanggapan",
                column: "id_user");

            migrationBuilder.CreateIndex(
                name: "IX_users_jurusan_id",
                table: "users",
                column: "jurusan_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bukti_pengaduan");

            migrationBuilder.DropTable(
                name: "catatan_pendampingan");

            migrationBuilder.DropTable(
                name: "catatan_tindak_lanjut");

            migrationBuilder.DropTable(
                name: "notifikasi");

            migrationBuilder.DropTable(
                name: "riwayat_status");

            migrationBuilder.DropTable(
                name: "rujukan");

            migrationBuilder.DropTable(
                name: "tanggapan");

            migrationBuilder.DropTable(
                name: "pengaduan");

            migrationBuilder.DropTable(
                name: "kategori");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "jurusan");
        }
    }
}
