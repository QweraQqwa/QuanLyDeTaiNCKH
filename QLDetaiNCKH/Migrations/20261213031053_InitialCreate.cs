using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLDetaiNCKH.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DotDangKys",
                columns: table => new
                {
                    MaDot = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamHoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayMo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayDong = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CapDeTai = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DotDangKys", x => x.MaDot);
                });

            migrationBuilder.CreateTable(
                name: "LinhVucs",
                columns: table => new
                {
                    MaLV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLV = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhVucs", x => x.MaLV);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    MaND = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HocHam = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HocVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Khoa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenDangNhap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatKhauHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.MaND);
                });

            migrationBuilder.CreateTable(
                name: "DeTais",
                columns: table => new
                {
                    MaDT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLV = table.Column<int>(type: "int", nullable: true),
                    MaDot = table.Column<int>(type: "int", nullable: true),
                    ChuNhiem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Khoa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MucTieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KinhPhi = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeTais", x => x.MaDT);
                    table.ForeignKey(
                        name: "FK_DeTais_DotDangKys_MaDot",
                        column: x => x.MaDot,
                        principalTable: "DotDangKys",
                        principalColumn: "MaDot");
                    table.ForeignKey(
                        name: "FK_DeTais_LinhVucs_MaLV",
                        column: x => x.MaLV,
                        principalTable: "LinhVucs",
                        principalColumn: "MaLV");
                });

            migrationBuilder.CreateTable(
                name: "DanhGias",
                columns: table => new
                {
                    MaDG = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDT = table.Column<int>(type: "int", nullable: false),
                    MaThanhVienHD = table.Column<int>(type: "int", nullable: false),
                    Vong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Diem = table.Column<float>(type: "real", nullable: true),
                    NhanXet = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGias", x => x.MaDG);
                    table.ForeignKey(
                        name: "FK_DanhGias_DeTais_MaDT",
                        column: x => x.MaDT,
                        principalTable: "DeTais",
                        principalColumn: "MaDT",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGias_NguoiDungs_MaThanhVienHD",
                        column: x => x.MaThanhVienHD,
                        principalTable: "NguoiDungs",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThanhVienDeTais",
                columns: table => new
                {
                    MaDT = table.Column<int>(type: "int", nullable: false),
                    MaNguoiDung = table.Column<int>(type: "int", nullable: false),
                    VaiTroTrongDeTai = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhVienDeTais", x => new { x.MaDT, x.MaNguoiDung });
                    table.ForeignKey(
                        name: "FK_ThanhVienDeTais_DeTais_MaDT",
                        column: x => x.MaDT,
                        principalTable: "DeTais",
                        principalColumn: "MaDT",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ThanhVienDeTais_NguoiDungs_MaNguoiDung",
                        column: x => x.MaNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DanhGias_MaDT",
                table: "DanhGias",
                column: "MaDT");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGias_MaThanhVienHD",
                table: "DanhGias",
                column: "MaThanhVienHD");

            migrationBuilder.CreateIndex(
                name: "IX_DeTais_MaDot",
                table: "DeTais",
                column: "MaDot");

            migrationBuilder.CreateIndex(
                name: "IX_DeTais_MaLV",
                table: "DeTais",
                column: "MaLV");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhVienDeTais_MaNguoiDung",
                table: "ThanhVienDeTais",
                column: "MaNguoiDung");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanhGias");

            migrationBuilder.DropTable(
                name: "ThanhVienDeTais");

            migrationBuilder.DropTable(
                name: "DeTais");

            migrationBuilder.DropTable(
                name: "NguoiDungs");

            migrationBuilder.DropTable(
                name: "DotDangKys");

            migrationBuilder.DropTable(
                name: "LinhVucs");
        }
    }
}
