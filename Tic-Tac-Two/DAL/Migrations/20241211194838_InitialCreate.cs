using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    BoardDimX = table.Column<int>(type: "INTEGER", nullable: false),
                    BoardDimY = table.Column<int>(type: "INTEGER", nullable: false),
                    GridDimX = table.Column<int>(type: "INTEGER", nullable: false),
                    GridDimY = table.Column<int>(type: "INTEGER", nullable: false),
                    MaximumPiecesForPlayer = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaveGames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    GameMode = table.Column<int>(type: "INTEGER", nullable: false),
                    XUser = table.Column<string>(type: "TEXT", nullable: true),
                    OUser = table.Column<string>(type: "TEXT", nullable: true),
                    SavedGameState = table.Column<string>(type: "TEXT", nullable: true),
                    FirstPlayerType = table.Column<int>(type: "INTEGER", nullable: false),
                    GameConfigurationForeignKey = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaveGames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaveGames_GameConfigurations_GameConfigurationForeignKey",
                        column: x => x.GameConfigurationForeignKey,
                        principalTable: "GameConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaveGames_GameConfigurationForeignKey",
                table: "SaveGames",
                column: "GameConfigurationForeignKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaveGames");

            migrationBuilder.DropTable(
                name: "GameConfigurations");
        }
    }
}
