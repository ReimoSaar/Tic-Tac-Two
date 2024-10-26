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
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    MaximumPiecesForPlayer = table.Column<int>(type: "INTEGER", nullable: false),
                    BoardDim_X = table.Column<int>(type: "INTEGER", nullable: false),
                    BoardDim_Y = table.Column<int>(type: "INTEGER", nullable: false),
                    GridDim_X = table.Column<int>(type: "INTEGER", nullable: false),
                    GridDim_Y = table.Column<int>(type: "INTEGER", nullable: false)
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
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    GameConfig = table.Column<string>(type: "TEXT", nullable: false),
                    GamePieces = table.Column<string>(type: "TEXT", nullable: false),
                    ActivePieceType = table.Column<int>(type: "INTEGER", nullable: false),
                    GridStartPoint_X = table.Column<int>(type: "INTEGER", nullable: false),
                    GridStartPoint_Y = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaveGames", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameConfigurations");

            migrationBuilder.DropTable(
                name: "SaveGames");
        }
    }
}
