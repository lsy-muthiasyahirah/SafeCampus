using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SafeCampus.Migrations
{
    /// <inheritdoc />
    public partial class TambahRujukanDanCatatanPendampingan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_catatan_pendampingan_id_admin",
                table: "catatan_pendampingan",
                column: "id_admin");

            migrationBuilder.CreateIndex(
                name: "IX_catatan_pendampingan_id_pengaduan",
                table: "catatan_pendampingan",
                column: "id_pengaduan");

            migrationBuilder.CreateIndex(
                name: "IX_rujukan_id_admin",
                table: "rujukan",
                column: "id_admin");

            migrationBuilder.CreateIndex(
                name: "IX_rujukan_id_pengaduan",
                table: "rujukan",
                column: "id_pengaduan");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "catatan_pendampingan");

            migrationBuilder.DropTable(
                name: "rujukan");
        }
    }
}
