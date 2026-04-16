using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyNhanSu.Migrations
{
    /// <inheritdoc />
    public partial class LinkChucVuToPhongBan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaPB",
                table: "ChucVus",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChucVus_MaPB",
                table: "ChucVus",
                column: "MaPB");

            migrationBuilder.AddForeignKey(
                name: "FK_ChucVus_PhongBans_MaPB",
                table: "ChucVus",
                column: "MaPB",
                principalTable: "PhongBans",
                principalColumn: "MaPB");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChucVus_PhongBans_MaPB",
                table: "ChucVus");

            migrationBuilder.DropIndex(
                name: "IX_ChucVus_MaPB",
                table: "ChucVus");

            migrationBuilder.DropColumn(
                name: "MaPB",
                table: "ChucVus");
        }
    }
}
