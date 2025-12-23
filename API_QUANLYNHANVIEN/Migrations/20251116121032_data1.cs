using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_QUANLYNHANVIEN.Migrations
{
    /// <inheritdoc />
    public partial class data1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuongs_NhanViens_NhanVienMaNhanVien",
                table: "BangLuongs");

            migrationBuilder.DropForeignKey(
                name: "FK_LichLamViecs_CaLamViecs_CaLamViecMaCa",
                table: "LichLamViecs");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanViens_PhongBans_PhongBanMaPhongBan",
                table: "NhanViens");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanViens_VaiTros_VaiTroMaVaiTro",
                table: "NhanViens");

            migrationBuilder.DropIndex(
                name: "IX_NhanViens_PhongBanMaPhongBan",
                table: "NhanViens");

            migrationBuilder.DropIndex(
                name: "IX_BangLuongs_NhanVienMaNhanVien",
                table: "BangLuongs");

            migrationBuilder.DropColumn(
                name: "NhanVienMaNhanVien",
                table: "BangLuongs");

            migrationBuilder.RenameColumn(
                name: "VaiTroMaVaiTro",
                table: "NhanViens",
                newName: "TrangThaiLamViecMaTrangThai");

            migrationBuilder.RenameColumn(
                name: "PhongBanMaPhongBan",
                table: "NhanViens",
                newName: "MaTrangThai");

            migrationBuilder.RenameIndex(
                name: "IX_NhanViens_VaiTroMaVaiTro",
                table: "NhanViens",
                newName: "IX_NhanViens_TrangThaiLamViecMaTrangThai");

            migrationBuilder.RenameColumn(
                name: "CaLamViecMaCa",
                table: "LichLamViecs",
                newName: "NhanVienMaNhanVien");

            migrationBuilder.RenameIndex(
                name: "IX_LichLamViecs_CaLamViecMaCa",
                table: "LichLamViecs",
                newName: "IX_LichLamViecs_NhanVienMaNhanVien");

            migrationBuilder.AddColumn<int>(
                name: "MaNhanVien",
                table: "LichLamViecs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_NhanViens_MaPhongBan",
                table: "NhanViens",
                column: "MaPhongBan");

            migrationBuilder.CreateIndex(
                name: "IX_NhanViens_MaVaiTro",
                table: "NhanViens",
                column: "MaVaiTro");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViecs_MaCa",
                table: "LichLamViecs",
                column: "MaCa");

            migrationBuilder.CreateIndex(
                name: "IX_Emails_MaNhanVien",
                table: "Emails",
                column: "MaNhanVien");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongs_NhanViens_MaNhanVien",
                table: "BangLuongs",
                column: "MaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Emails_NhanViens_MaNhanVien",
                table: "Emails",
                column: "MaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_LichLamViecs_CaLamViecs_MaCa",
                table: "LichLamViecs",
                column: "MaCa",
                principalTable: "CaLamViecs",
                principalColumn: "MaCa",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichLamViecs_NhanViens_NhanVienMaNhanVien",
                table: "LichLamViecs",
                column: "NhanVienMaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien");

            migrationBuilder.AddForeignKey(
                name: "FK_NhanViens_PhongBans_MaPhongBan",
                table: "NhanViens",
                column: "MaPhongBan",
                principalTable: "PhongBans",
                principalColumn: "MaPhongBan",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NhanViens_TrangThaiLamViecs_TrangThaiLamViecMaTrangThai",
                table: "NhanViens",
                column: "TrangThaiLamViecMaTrangThai",
                principalTable: "TrangThaiLamViecs",
                principalColumn: "MaTrangThai");

            migrationBuilder.AddForeignKey(
                name: "FK_NhanViens_VaiTros_MaVaiTro",
                table: "NhanViens",
                column: "MaVaiTro",
                principalTable: "VaiTros",
                principalColumn: "MaVaiTro",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BangLuongs_NhanViens_MaNhanVien",
                table: "BangLuongs");

            migrationBuilder.DropForeignKey(
                name: "FK_Emails_NhanViens_MaNhanVien",
                table: "Emails");

            migrationBuilder.DropForeignKey(
                name: "FK_LichLamViecs_CaLamViecs_MaCa",
                table: "LichLamViecs");

            migrationBuilder.DropForeignKey(
                name: "FK_LichLamViecs_NhanViens_NhanVienMaNhanVien",
                table: "LichLamViecs");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanViens_PhongBans_MaPhongBan",
                table: "NhanViens");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanViens_TrangThaiLamViecs_TrangThaiLamViecMaTrangThai",
                table: "NhanViens");

            migrationBuilder.DropForeignKey(
                name: "FK_NhanViens_VaiTros_MaVaiTro",
                table: "NhanViens");

            migrationBuilder.DropIndex(
                name: "IX_NhanViens_MaPhongBan",
                table: "NhanViens");

            migrationBuilder.DropIndex(
                name: "IX_NhanViens_MaVaiTro",
                table: "NhanViens");

            migrationBuilder.DropIndex(
                name: "IX_LichLamViecs_MaCa",
                table: "LichLamViecs");

            migrationBuilder.DropIndex(
                name: "IX_Emails_MaNhanVien",
                table: "Emails");

            migrationBuilder.DropColumn(
                name: "MaNhanVien",
                table: "LichLamViecs");

            migrationBuilder.RenameColumn(
                name: "TrangThaiLamViecMaTrangThai",
                table: "NhanViens",
                newName: "VaiTroMaVaiTro");

            migrationBuilder.RenameColumn(
                name: "MaTrangThai",
                table: "NhanViens",
                newName: "PhongBanMaPhongBan");

            migrationBuilder.RenameIndex(
                name: "IX_NhanViens_TrangThaiLamViecMaTrangThai",
                table: "NhanViens",
                newName: "IX_NhanViens_VaiTroMaVaiTro");

            migrationBuilder.RenameColumn(
                name: "NhanVienMaNhanVien",
                table: "LichLamViecs",
                newName: "CaLamViecMaCa");

            migrationBuilder.RenameIndex(
                name: "IX_LichLamViecs_NhanVienMaNhanVien",
                table: "LichLamViecs",
                newName: "IX_LichLamViecs_CaLamViecMaCa");

            migrationBuilder.AddColumn<int>(
                name: "NhanVienMaNhanVien",
                table: "BangLuongs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NhanViens_PhongBanMaPhongBan",
                table: "NhanViens",
                column: "PhongBanMaPhongBan");

            migrationBuilder.CreateIndex(
                name: "IX_BangLuongs_NhanVienMaNhanVien",
                table: "BangLuongs",
                column: "NhanVienMaNhanVien");

            migrationBuilder.AddForeignKey(
                name: "FK_BangLuongs_NhanViens_NhanVienMaNhanVien",
                table: "BangLuongs",
                column: "NhanVienMaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien");

            migrationBuilder.AddForeignKey(
                name: "FK_LichLamViecs_CaLamViecs_CaLamViecMaCa",
                table: "LichLamViecs",
                column: "CaLamViecMaCa",
                principalTable: "CaLamViecs",
                principalColumn: "MaCa");

            migrationBuilder.AddForeignKey(
                name: "FK_NhanViens_PhongBans_PhongBanMaPhongBan",
                table: "NhanViens",
                column: "PhongBanMaPhongBan",
                principalTable: "PhongBans",
                principalColumn: "MaPhongBan");

            migrationBuilder.AddForeignKey(
                name: "FK_NhanViens_VaiTros_VaiTroMaVaiTro",
                table: "NhanViens",
                column: "VaiTroMaVaiTro",
                principalTable: "VaiTros",
                principalColumn: "MaVaiTro");
        }
    }
}
