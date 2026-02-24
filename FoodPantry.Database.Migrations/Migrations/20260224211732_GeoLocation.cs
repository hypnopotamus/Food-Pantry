using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Text.Json;

#nullable disable

namespace FoodPantry.Database.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class GeoLocation : Migration
    {
        private record Country(string CountryName, string Border);
        private record State(string StateName, string CountryName, string Border);
        private record City(string Name, string StateName, string CountryName, string Location);

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Scope",
                table: "FoodPantryListPages");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "FoodPantryListPages");

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "FoodPantryListPages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "FoodPantryListPages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "FoodPantryListPages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Border = table.Column<Geometry>(type: "geography", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "States",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Border = table.Column<Geometry>(type: "geography", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_States", x => x.Id);
                    table.ForeignKey(
                        name: "FK_States_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<Point>(type: "geography", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodPantryListPages_CityId",
                table: "FoodPantryListPages",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodPantryListPages_CountryId",
                table: "FoodPantryListPages",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodPantryListPages_StateId",
                table: "FoodPantryListPages",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_StateId",
                table: "Cities",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_States_CountryId",
                table: "States",
                column: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodPantryListPages_Cities_CityId",
                table: "FoodPantryListPages",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodPantryListPages_Countries_CountryId",
                table: "FoodPantryListPages",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodPantryListPages_States_StateId",
                table: "FoodPantryListPages",
                column: "StateId",
                principalTable: "States",
                principalColumn: "Id");

            var geometryReader = new WKTReader(Geometry.DefaultFactory);
            var pointReader = new WKTReader((Point.DefaultFactory));
            static string Hex(Geometry geometry) => $"0x{string.Concat(geometry.AsBinary().Select(b => b.ToString("X2")))}";

            var countries = JsonSerializer.Deserialize<Country[]>(File.ReadAllText("Migrations/20260224211732_GeoLocation_countries.json"))
                .Select(c => new { c.CountryName, Border = Hex(geometryReader.Read(c.Border)) })
                .ToArray();
            var states = JsonSerializer.Deserialize<State[]>(File.ReadAllText("Migrations/20260224211732_GeoLocation_states.json"))
                .Select(s => new { s.StateName, s.CountryName, Border = Hex(geometryReader.Read(s.Border)) })
                .ToArray();
            var cities = JsonSerializer.Deserialize<City[]>(File.ReadAllText("Migrations/20260224211732_GeoLocation_cities.json"))
                .Select(c => new { c.Name, c.StateName, c.CountryName, Location = Hex(pointReader.Read(c.Location)) })
                .ToArray();

            foreach (var countryChunk in countries.Chunk(500))
            {
                migrationBuilder.Sql(
                    $$"""
                      INSERT INTO Countries(Name, Border)
                      VALUES
                      {{string.Join(",", countryChunk.Select(c => $"('{c.CountryName.Replace("'", "''")}', geography::STGeomFromWKB({c.Border}, 4326))"))}}
                      """
                );
            }

            foreach (var stateChunk in states.Chunk(500))
            {
                migrationBuilder.Sql(
                    $$"""
                      INSERT INTO States(Name, Border, CountryId)
                      VALUES
                      {{string.Join(",", stateChunk.Select(s => $"('{s.StateName.Replace("'", "''")}', geography::STGeomFromWKB({s.Border}, 4326), (SELECT Id FROM Countries WHERE Name = '{s.CountryName.Replace("'", "''")}'))"))}}
                      """
                );
            }

            foreach (var citiesChunk in cities.Chunk(500))
            {
                migrationBuilder.Sql(
                    $$"""
                      INSERT INTO Cities(Name, Location, StateId)
                      VALUES
                      {{string.Join(",", citiesChunk.Select(c => $"('{c.Name.Replace("'", "''")}', geography::STGeomFromWKB({c.Location}, 4326), (SELECT Id FROM States WHERE Name = '{c.StateName.Replace("'", "''")}'))"))}}
                      """
                );
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodPantryListPages_Cities_CityId",
                table: "FoodPantryListPages");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodPantryListPages_Countries_CountryId",
                table: "FoodPantryListPages");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodPantryListPages_States_StateId",
                table: "FoodPantryListPages");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "States");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_FoodPantryListPages_CityId",
                table: "FoodPantryListPages");

            migrationBuilder.DropIndex(
                name: "IX_FoodPantryListPages_CountryId",
                table: "FoodPantryListPages");

            migrationBuilder.DropIndex(
                name: "IX_FoodPantryListPages_StateId",
                table: "FoodPantryListPages");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "FoodPantryListPages");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "FoodPantryListPages");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "FoodPantryListPages");

            migrationBuilder.AddColumn<int>(
                name: "Scope",
                table: "FoodPantryListPages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "FoodPantryListPages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
