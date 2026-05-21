using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KargoTakipSistemi.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Subeler",
                columns: table => new
                {
                    SubeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubeAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sehir = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subeler", x => x.SubeId);
                });

            migrationBuilder.CreateTable(
                name: "Kargolar",
                columns: table => new
                {
                    KargoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TakipNumarasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gonderici = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alici = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kargolar", x => x.KargoId);
                    table.ForeignKey(
                        name: "FK_Kargolar_Subeler_SubeId",
                        column: x => x.SubeId,
                        principalTable: "Subeler",
                        principalColumn: "SubeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DurumKayitlari",
                columns: table => new
                {
                    KayitId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurumAciklamasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KargoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DurumKayitlari", x => x.KayitId);
                    table.ForeignKey(
                        name: "FK_DurumKayitlari_Kargolar_KargoId",
                        column: x => x.KargoId,
                        principalTable: "Kargolar",
                        principalColumn: "KargoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DurumKayitlari_KargoId",
                table: "DurumKayitlari",
                column: "KargoId");

            migrationBuilder.CreateIndex(
                name: "IX_Kargolar_SubeId",
                table: "Kargolar",
                column: "SubeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DurumKayitlari");

            migrationBuilder.DropTable(
                name: "Kargolar");

            migrationBuilder.DropTable(
                name: "Subeler");
        }
    }
}
