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
                    GameConfig = table.Column<string>(type: "TEXT", nullable: false),
                    GamePieces = table.Column<string>(type: "TEXT", nullable: false),
                    ActivePieceType = table.Column<int>(type: "INTEGER", nullable: false),
                    GridStartPointX = table.Column<int>(type: "INTEGER", nullable: false),
                    GridStartPointY = table.Column<int>(type: "INTEGER", nullable: false)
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
