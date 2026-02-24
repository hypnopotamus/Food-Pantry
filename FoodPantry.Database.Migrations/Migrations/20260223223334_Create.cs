using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodPantry.Database.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FoodPantries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodPantries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FoodPantryListPages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Scope = table.Column<int>(type: "int", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FoodPantryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodPantryListPages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FoodPantryListPages_FoodPantries_FoodPantryId",
                        column: x => x.FoodPantryId,
                        principalTable: "FoodPantries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FoodPantryNeededItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FoodPantryId = table.Column<int>(type: "int", nullable: false),
                    FoodPantryListPageId = table.Column<int>(type: "int", nullable: false),
                    LastWrittenUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodPantryNeededItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FoodPantryNeededItems_FoodPantries_FoodPantryId",
                        column: x => x.FoodPantryId,
                        principalTable: "FoodPantries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FoodPantryNeededItems_FoodPantryListPages_FoodPantryListPageId",
                        column: x => x.FoodPantryListPageId,
                        principalTable: "FoodPantryListPages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodPantryListPages_FoodPantryId",
                table: "FoodPantryListPages",
                column: "FoodPantryId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodPantryNeededItems_FoodPantryId",
                table: "FoodPantryNeededItems",
                column: "FoodPantryId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodPantryNeededItems_FoodPantryListPageId",
                table: "FoodPantryNeededItems",
                column: "FoodPantryListPageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FoodPantryNeededItems");

            migrationBuilder.DropTable(
                name: "FoodPantryListPages");

            migrationBuilder.DropTable(
                name: "FoodPantries");
        }
    }
}
