using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_QUANLYNHANVIEN.Migrations
{
    /// <inheritdoc />
    public partial class f1110 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DonNghiPheps");

            migrationBuilder.CreateTable(
                name: "DonXinNghiPheps",
                columns: table => new
                {
                    MaDon = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNhanVien = table.Column<int>(type: "int", nullable: false),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdminDuyetId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonXinNghiPheps", x => x.MaDon);
                    table.ForeignKey(
                        name: "FK_DonXinNghiPheps_Admins_AdminDuyetId",
                        column: x => x.AdminDuyetId,
                        principalTable: "Admins",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_DonXinNghiPheps_NhanViens_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanViens",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DonXinNghiPheps_AdminDuyetId",
                table: "DonXinNghiPheps",
                column: "AdminDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_DonXinNghiPheps_MaNhanVien",
                table: "DonXinNghiPheps",
                column: "MaNhanVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DonXinNghiPheps");

            migrationBuilder.CreateTable(
                name: "DonNghiPheps",
                columns: table => new
                {
                    MaDon = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminDuyetId = table.Column<int>(type: "int", nullable: true),
                    MaNhanVien = table.Column<int>(type: "int", nullable: false),
                    LoaiNghi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LyDo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonNghiPheps", x => x.MaDon);
                    table.ForeignKey(
                        name: "FK_DonNghiPheps_Admins_AdminDuyetId",
                        column: x => x.AdminDuyetId,
                        principalTable: "Admins",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_DonNghiPheps_NhanViens_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanViens",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DonNghiPheps_AdminDuyetId",
                table: "DonNghiPheps",
                column: "AdminDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_DonNghiPheps_MaNhanVien",
                table: "DonNghiPheps",
                column: "MaNhanVien");
        }
    }
}
