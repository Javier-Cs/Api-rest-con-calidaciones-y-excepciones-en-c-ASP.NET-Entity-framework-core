using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace apiPeli.Migrations
{
    /// <inheritdoc />
    public partial class Peliculas_tbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "movie");

            migrationBuilder.CreateTable(
                name: "Peliculas_tbl",
                schema: "movie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    author = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    productora = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    datePublication = table.Column<DateTime>(type: "datetime2", nullable: false),
                    dateAddTvBox = table.Column<DateTime>(type: "datetime2", nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    state = table.Column<bool>(type: "bit", nullable: false),
                    gene = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Peliculas_tbl", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Peliculas_tbl_Id",
                schema: "movie",
                table: "Peliculas_tbl",
                column: "Id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Peliculas_tbl",
                schema: "movie");
        }
    }
}
