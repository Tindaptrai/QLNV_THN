using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_QUANLYNHANVIEN.Migrations
{
    /// <inheritdoc />
    public partial class data2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichLamViecs_NhanViens_NhanVienMaNhanVien",
                table: "LichLamViecs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LichLamViecs",
                table: "LichLamViecs");

            migrationBuilder.DropIndex(
                name: "IX_LichLamViecs_NhanVienMaNhanVien",
                table: "LichLamViecs");

            migrationBuilder.DropColumn(
                name: "NhanVienMaNhanVien",
                table: "LichLamViecs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LichLamViecs",
                table: "LichLamViecs",
                columns: new[] { "MaNhanVien", "NgayLamViec", "MaCa" });

            migrationBuilder.AddForeignKey(
                name: "FK_LichLamViecs_NhanViens_MaNhanVien",
                table: "LichLamViecs",
                column: "MaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichLamViecs_NhanViens_MaNhanVien",
                table: "LichLamViecs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LichLamViecs",
                table: "LichLamViecs");

            migrationBuilder.AddColumn<int>(
                name: "NhanVienMaNhanVien",
                table: "LichLamViecs",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_LichLamViecs",
                table: "LichLamViecs",
                columns: new[] { "NgayLamViec", "MaCa" });

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViecs_NhanVienMaNhanVien",
                table: "LichLamViecs",
                column: "NhanVienMaNhanVien");

            migrationBuilder.AddForeignKey(
                name: "FK_LichLamViecs_NhanViens_NhanVienMaNhanVien",
                table: "LichLamViecs",
                column: "NhanVienMaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien");
        }
    }
}
