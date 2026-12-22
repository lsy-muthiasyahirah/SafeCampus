using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SafeCampus.Migrations
{
    /// <inheritdoc />
    public partial class TambahInformasiPelaku : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "asal_pelaku",
                table: "pengaduan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "jurusan_pelaku",
                table: "pengaduan",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "keterangan_pelaku",
                table: "pengaduan",
                type: "text",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "mengenal_pelaku",
                table: "pengaduan",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "nama_pelaku",
                table: "pengaduan",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "asal_pelaku",
                table: "pengaduan");

            migrationBuilder.DropColumn(
                name: "jurusan_pelaku",
                table: "pengaduan");

            migrationBuilder.DropColumn(
                name: "keterangan_pelaku",
                table: "pengaduan");

            migrationBuilder.DropColumn(
                name: "mengenal_pelaku",
                table: "pengaduan");

            migrationBuilder.DropColumn(
                name: "nama_pelaku",
                table: "pengaduan");
        }
    }
}
