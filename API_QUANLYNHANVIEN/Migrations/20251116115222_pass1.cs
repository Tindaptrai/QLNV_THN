using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_QUANLYNHANVIEN.Migrations
{
    /// <inheritdoc />
    public partial class pass1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaVaiTro",
                table: "Admins",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VaiTroMaVaiTro",
                table: "Admins",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Admins_VaiTroMaVaiTro",
                table: "Admins",
                column: "VaiTroMaVaiTro");

            migrationBuilder.AddForeignKey(
                name: "FK_Admins_VaiTros_VaiTroMaVaiTro",
                table: "Admins",
                column: "VaiTroMaVaiTro",
                principalTable: "VaiTros",
                principalColumn: "MaVaiTro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Admins_VaiTros_VaiTroMaVaiTro",
                table: "Admins");

            migrationBuilder.DropIndex(
                name: "IX_Admins_VaiTroMaVaiTro",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "MaVaiTro",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "VaiTroMaVaiTro",
                table: "Admins");
        }
    }
}
