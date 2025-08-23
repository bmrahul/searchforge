using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SearchForge.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IndexConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AISearchEndpoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QueryKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Indexes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Product = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndexConfigs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "IndexConfigs",
                columns: new[] { "Id", "AISearchEndpoint", "Indexes", "Product", "QueryKey" },
                values: new object[,]
                {
                    { 1, "https://first-searchservice.search.windows.net", "aisearch-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 2, "https://first-searchservice.search.windows.net", "app-first-ai-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 3, "https://first-searchservice.search.windows.net", "appsearchzipfiles-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 4, "https://first-searchservice.search.windows.net", "azureblob-appsearch-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 5, "https://first-searchservice.search.windows.net", "azureblob-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 6, "https://first-searchservice.search.windows.net", "fileserveraisearch-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 7, "https://first-searchservice.search.windows.net", "fileserveraisearch1-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 8, "https://first-searchservice.search.windows.net", "fileservertest-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 9, "https://first-searchservice.search.windows.net", "firstdev-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 10, "https://first-searchservice.search.windows.net", "firstfiletest-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 11, "https://first-searchservice.search.windows.net", "testdataset-index", "First", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 12, "https://first-searchservice.search.windows.net", "alirts-aisearch-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 13, "https://first-searchservice.search.windows.net", "app-alirts-ai-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 14, "https://first-searchservice.search.windows.net", "alirts-appsearchzipfiles-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 15, "https://first-searchservice.search.windows.net", "alirts-azureblob-appsearch-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 16, "https://first-searchservice.search.windows.net", "alirts-azureblob-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 17, "https://first-searchservice.search.windows.net", "alirts-fileserveraisearch-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 18, "https://first-searchservice.search.windows.net", "alirts-fileserveraisearch1-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 19, "https://first-searchservice.search.windows.net", "alirts-fileservertest-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 20, "https://first-searchservice.search.windows.net", "alirtsdev-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 21, "https://first-searchservice.search.windows.net", "alirtsfiletest-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" },
                    { 22, "https://first-searchservice.search.windows.net", "alirts-testdataset-index", "Alirts", "DEzm4cWgu7qURetyqbqQFZb5nd0VmMJeGnhkYcTJXfAzSeD1fYfx" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IndexConfigs");
        }
    }
}
