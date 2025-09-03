using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DNUResourceBooker.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoaiTaiNguyens",
                columns: table => new
                {
                    LoaiTaiNguyenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrangThaiHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiTaiNguyens", x => x.LoaiTaiNguyenId);
                });

            migrationBuilder.CreateTable(
                name: "VaiTros",
                columns: table => new
                {
                    VaiTroId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTros", x => x.VaiTroId);
                });

            migrationBuilder.CreateTable(
                name: "TaiNguyens",
                columns: table => new
                {
                    TaiNguyenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTaiNguyen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ViTri = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SucChua = table.Column<int>(type: "int", nullable: true),
                    AnhMinhHoa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KhaDung = table.Column<bool>(type: "bit", nullable: false),
                    DangBaoTri = table.Column<bool>(type: "bit", nullable: false),
                    GhiChuBaoTri = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoaiTaiNguyenId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiNguyens", x => x.TaiNguyenId);
                    table.ForeignKey(
                        name: "FK_TaiNguyens_LoaiTaiNguyens_LoaiTaiNguyenId",
                        column: x => x.LoaiTaiNguyenId,
                        principalTable: "LoaiTaiNguyens",
                        principalColumn: "LoaiTaiNguyenId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    NguoiDungId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MatKhauHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MaSinhVien = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Khoa = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DaXacThucEmail = table.Column<bool>(type: "bit", nullable: false),
                    MaXacThucEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianXacThucEmail = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThaiHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    VaiTroId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.NguoiDungId);
                    table.ForeignKey(
                        name: "FK_NguoiDungs_VaiTros_VaiTroId",
                        column: x => x.VaiTroId,
                        principalTable: "VaiTros",
                        principalColumn: "VaiTroId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichTaiNguyens",
                columns: table => new
                {
                    LichTaiNguyenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiDungId = table.Column<int>(type: "int", nullable: false),
                    TaiNguyenId = table.Column<int>(type: "int", nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MucDichSuDung = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TrangThaiDatCho = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiDuyetId = table.Column<int>(type: "int", nullable: true),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LyDoTuChoi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichTaiNguyens", x => x.LichTaiNguyenId);
                    table.CheckConstraint("CK_TrangThaiDatCho", "TrangThaiDatCho IN ('Pending', 'Approved', 'CancelledByUser', 'CancelledByAdmin', 'Completed')");
                    table.ForeignKey(
                        name: "FK_LichTaiNguyens_NguoiDungs_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDungs",
                        principalColumn: "NguoiDungId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichTaiNguyens_NguoiDungs_NguoiDuyetId",
                        column: x => x.NguoiDuyetId,
                        principalTable: "NguoiDungs",
                        principalColumn: "NguoiDungId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichTaiNguyens_TaiNguyens_TaiNguyenId",
                        column: x => x.TaiNguyenId,
                        principalTable: "TaiNguyens",
                        principalColumn: "TaiNguyenId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "LoaiTaiNguyens",
                columns: new[] { "LoaiTaiNguyenId", "Icon", "MoTa", "NgayTao", "TenLoai", "TrangThaiHoatDong" },
                values: new object[,]
                {
                    { 1, "fas fa-chalkboard", "Phong hoc ly thuyet", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phong hoc", true },
                    { 2, "fas fa-laptop", "Phong thuc hanh may tinh", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phong lab", true },
                    { 3, "fas fa-users", "Phong hop, hoi thao", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phong hop", true },
                    { 4, "fas fa-projector", "May chieu, thiet bi trinh chieu", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "May chieu", true },
                    { 5, "fas fa-laptop", "Laptop, may tinh xach tay", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop", true }
                });

            migrationBuilder.InsertData(
                table: "VaiTros",
                columns: new[] { "VaiTroId", "MoTa", "TenVaiTro" },
                values: new object[,]
                {
                    { 1, "Quan tri vien he thong", "Admin" },
                    { 2, "Nguoi dung thong thuong", "User" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_LichTaiNguyens_NguoiDungId_ThoiGianBatDau",
                table: "LichTaiNguyens",
                columns: new[] { "NguoiDungId", "ThoiGianBatDau" });

            migrationBuilder.CreateIndex(
                name: "IX_LichTaiNguyens_NguoiDuyetId",
                table: "LichTaiNguyens",
                column: "NguoiDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTaiNguyens_TaiNguyenId_ThoiGianBatDau_ThoiGianKetThuc",
                table: "LichTaiNguyens",
                columns: new[] { "TaiNguyenId", "ThoiGianBatDau", "ThoiGianKetThuc" });

            migrationBuilder.CreateIndex(
                name: "IX_LoaiTaiNguyens_TenLoai",
                table: "LoaiTaiNguyens",
                column: "TenLoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungs_Email",
                table: "NguoiDungs",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungs_VaiTroId",
                table: "NguoiDungs",
                column: "VaiTroId");

            migrationBuilder.CreateIndex(
                name: "IX_TaiNguyens_LoaiTaiNguyenId",
                table: "TaiNguyens",
                column: "LoaiTaiNguyenId");

            migrationBuilder.CreateIndex(
                name: "IX_VaiTros_TenVaiTro",
                table: "VaiTros",
                column: "TenVaiTro",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LichTaiNguyens");

            migrationBuilder.DropTable(
                name: "NguoiDungs");

            migrationBuilder.DropTable(
                name: "TaiNguyens");

            migrationBuilder.DropTable(
                name: "VaiTros");

            migrationBuilder.DropTable(
                name: "LoaiTaiNguyens");
        }
    }
}
