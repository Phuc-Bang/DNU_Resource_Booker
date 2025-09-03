using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DNUResourceBooker.API.Migrations
{
    /// <inheritdoc />
    public partial class AddNgayTaoAndTrangThaiHoatDongToVaiTro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTao",
                table: "VaiTros",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "TrangThaiHoatDong",
                table: "VaiTros",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "VaiTros",
                keyColumn: "VaiTroId",
                keyValue: 1,
                columns: new[] { "NgayTao", "TrangThaiHoatDong" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true });

            migrationBuilder.UpdateData(
                table: "VaiTros",
                keyColumn: "VaiTroId",
                keyValue: 2,
                columns: new[] { "NgayTao", "TrangThaiHoatDong" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NgayTao",
                table: "VaiTros");

            migrationBuilder.DropColumn(
                name: "TrangThaiHoatDong",
                table: "VaiTros");
        }
    }
}
