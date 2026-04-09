using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SozlukMVC.Migrations
{
    /// <inheritdoc />
    public partial class Sozluk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kelimeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Metin = table.Column<int>(type: "INTEGER", nullable: false),
                    Anlam = table.Column<int>(type: "INTEGER", nullable: false),
                    Cumle = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kelimeler", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kelimeler");
        }
    }
}
