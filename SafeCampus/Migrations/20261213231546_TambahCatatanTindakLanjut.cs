using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SafeCampus.Migrations
{
    /// <inheritdoc />
    public partial class TambahCatatanTindakLanjut : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_catatan_tindak_lanjut_id_admin",
                table: "catatan_tindak_lanjut",
                column: "id_admin");

            migrationBuilder.CreateIndex(
                name: "IX_catatan_tindak_lanjut_id_pengaduan",
                table: "catatan_tindak_lanjut",
                column: "id_pengaduan");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "catatan_tindak_lanjut");
        }
    }
}
