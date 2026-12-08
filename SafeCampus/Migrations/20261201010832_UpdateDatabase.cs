using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SafeCampus.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "kategori",
                keyColumn: "id_kategori",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 2,
                column: "nama_jurusan",
                value: "Sains Data");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 3,
                column: "nama_jurusan",
                value: "Manajemen Bisnis");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 4,
                column: "nama_jurusan",
                value: "Manajemen Logistik");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 6,
                column: "nama_jurusan",
                value: "Logistik Bisnis");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 7,
                column: "nama_jurusan",
                value: "Manajemen Rekayasa");

            migrationBuilder.InsertData(
                table: "jurusan",
                columns: new[] { "id_jurusan", "nama_jurusan" },
                values: new object[,]
                {
                    { 8, "Administrasi Logistik" },
                    { 9, "Bisnis Digital" },
                    { 10, "Manajemen Transportasi" },
                    { 11, "Manajemen" }
                });

            migrationBuilder.UpdateData(
                table: "kategori",
                keyColumn: "id_kategori",
                keyValue: 4,
                columns: new[] { "deskripsi", "nama_kategori" },
                values: new object[] { "Kecurangan, plagiarisme, atau pelanggaran aturan akademik lainnya.", "Pelanggaran Akademik" });

            migrationBuilder.UpdateData(
                table: "kategori",
                keyColumn: "id_kategori",
                keyValue: 5,
                columns: new[] { "deskripsi", "nama_kategori" },
                values: new object[] { "Pengaduan yang tidak termasuk kategori di atas.", "Lainnya" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 11);

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 2,
                column: "nama_jurusan",
                value: "Sistem Informasi");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 3,
                column: "nama_jurusan",
                value: "Teknik Elektro");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 4,
                column: "nama_jurusan",
                value: "Manajemen");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 6,
                column: "nama_jurusan",
                value: "Ilmu Hukum");

            migrationBuilder.UpdateData(
                table: "jurusan",
                keyColumn: "id_jurusan",
                keyValue: 7,
                column: "nama_jurusan",
                value: "Psikologi");

            migrationBuilder.UpdateData(
                table: "kategori",
                keyColumn: "id_kategori",
                keyValue: 4,
                columns: new[] { "deskripsi", "nama_kategori" },
                values: new object[] { "Keluhan terkait kerusakan atau ketidaksesuaian fasilitas kampus.", "Fasilitas Kampus" });

            migrationBuilder.UpdateData(
                table: "kategori",
                keyColumn: "id_kategori",
                keyValue: 5,
                columns: new[] { "deskripsi", "nama_kategori" },
                values: new object[] { "Kecurangan, plagiarisme, atau pelanggaran aturan akademik lainnya.", "Pelanggaran Akademik" });

            migrationBuilder.InsertData(
                table: "kategori",
                columns: new[] { "id_kategori", "deskripsi", "nama_kategori" },
                values: new object[] { 6, "Pengaduan yang tidak termasuk kategori di atas.", "Lainnya" });
        }
    }
}
