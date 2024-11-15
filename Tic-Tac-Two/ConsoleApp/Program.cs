using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using ConsoleUI;
using DAL;
using DAL.configRepository;
using DAL.gameRepository;
using Domain;
using GameBrain;
using Microsoft.EntityFrameworkCore;
using Shared;
using Tic_Tac_Two;

bool isGameOver;

if (!Directory.Exists(FileHelper.BasePath)) {
    Directory.CreateDirectory(FileHelper.BasePath);
}
var connectionString = $"Data Source={FileHelper.BasePath}app.db";
var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite(connectionString)
    .EnableDetailedErrors()
    .EnableSensitiveDataLogging()
    .Options;
using var ctx = new AppDbContext(contextOptions);
ctx.Database.Migrate();

while (true) {
    isGameOver = false;

    GameConfiguration gameConfiguration = null!;
    SavedGameState? savedGame = null;
    IGameRepository gameRepository = new GameRepositoryDb(ctx);
    IConfigRepository configRepository = new ConfigRepositoryDb(ctx);

    if (gameRepository.GetSaveGameNames().Count > 0) {
        new InputHandler<object>("What would you like to do?", null)
            .AddExtraInput("N", () => gameConfiguration = GameConfigurationFactory.Create(configRepository), "New game.")
            .AddExtraInput("C", () => {
                var saveGame = SaveGameSelector.SelectSaveGame(gameRepository);
                gameConfiguration = saveGame.GameConfig;
                savedGame = new SavedGameState(
                    saveGame.GamePieces,
                    saveGame.ActivePieceType,
                    new Vector2(saveGame.GridStartPointX, saveGame.GridStartPointY)
                    );
            }, "Continue.")
            .ReadLine();
    }
    else {
        gameConfiguration = GameConfigurationFactory.Create(configRepository);
    }

    TicTacTwoBrain ticTacTwoBrain = new(
        new Vector2(gameConfiguration.BoardDimX, gameConfiguration.BoardDimY),
        new Vector2(gameConfiguration.GridDimX, gameConfiguration.GridDimY),
        savedGame
    );

    while (!isGameOver) {
        BoardRenderer.Render(ticTacTwoBrain);
        Console.WriteLine($"{ticTacTwoBrain.ActivePieceType}'s turn.");
        Vector2? coordinates = GetFirstCoordinatesFromInput(
            ticTacTwoBrain,
            gameConfiguration,
            gameRepository
        );
        if (coordinates != null) {
            if (ticTacTwoBrain.GetGamePiece(coordinates) == EGamePieceType.Empty) {
                ticTacTwoBrain.MakeAMove(coordinates);
            }
            else if (ticTacTwoBrain.GetGamePiece(coordinates) == ticTacTwoBrain.ActivePieceType &&
                     ticTacTwoBrain.PlayerPiecesPlacedCounter[ticTacTwoBrain.ActivePieceType] >= 2) {
                BoardRenderer.Render(ticTacTwoBrain, coordinates);
                Vector2? moveCoordinate = GetSecondCoordinatesFromInput(ticTacTwoBrain);
                if (moveCoordinate == null) continue;
                ticTacTwoBrain.MakeAMove(coordinates, moveCoordinate);
            }
        }

        if (!ticTacTwoBrain.XHasWon && !ticTacTwoBrain.OHasWon) {
            continue;
        }

        if (ticTacTwoBrain.XHasWon && ticTacTwoBrain.OHasWon) {
            Console.WriteLine("It's a tie!");
        }
        else if (ticTacTwoBrain.XHasWon) {
            Console.WriteLine("X has won the game!");
        }
        else if (ticTacTwoBrain.OHasWon) {
            Console.WriteLine("O has won the game!");
        }


        BoardRenderer.Render(ticTacTwoBrain);
        isGameOver = true;
    }
}

return;

void AddGridMoveInput(
    InputHandler<Vector2> inputHandler,
    Vector2 direction,
    string key,
    string description,
    TicTacTwoBrain ticTacTwoBrain
) {
    var gridStartPosAfterMoving = ticTacTwoBrain.GridStartPoint + direction;
    var gridEndPosAfterMoving = ticTacTwoBrain.GridEndPoint + direction;
    if (gridStartPosAfterMoving.X >= 0 &&
        gridEndPosAfterMoving.X < ticTacTwoBrain.BoardSize.X &&
        gridStartPosAfterMoving.Y >= 0 &&
        gridEndPosAfterMoving.Y < ticTacTwoBrain.BoardSize.Y) {
        inputHandler.AddExtraInput(key, () => { ticTacTwoBrain.MoveGrid(direction); }, description);
    }
}

Vector2? GetFirstCoordinatesFromInput(
    TicTacTwoBrain ticTacTwoBrain,
    GameConfiguration gameConfiguration,
    IGameRepository gameRepository
) {
    int maxGamePieces = gameConfiguration.MaximumPiecesForPlayer;
    Vector2 boardDim = new Vector2(gameConfiguration.BoardDimX, gameConfiguration.BoardDimY);

    InputHandler<Vector2> inputHandler =
        new InputHandler<Vector2>("Enter coordinates. e.g 1,1", new BoardCoordinateInputParser())
            .AddExtraValidation(
                userInput => ticTacTwoBrain.PlayerPiecesPlacedCounter[ticTacTwoBrain.ActivePieceType] < maxGamePieces ||
                             ticTacTwoBrain.GetGamePiece(userInput) != EGamePieceType.Empty,
                $"Pieces placed: {ticTacTwoBrain.PlayerPiecesPlacedCounter[ticTacTwoBrain.ActivePieceType]}/{maxGamePieces}"
            )
            .AddExtraValidation(
                userInput => userInput.X <= ticTacTwoBrain.GridEndPoint.X &&
                             userInput.X >= ticTacTwoBrain.GridStartPoint.X &&
                             userInput.Y <= ticTacTwoBrain.GridEndPoint.Y &&
                             userInput.Y >= ticTacTwoBrain.GridStartPoint.Y ||
                             userInput.X < boardDim.X &&
                             userInput.X >= 0 &&
                             userInput.Y < boardDim.Y &&
                             userInput.Y >= 0 &&
                             ticTacTwoBrain.GetGamePiece(userInput) == ticTacTwoBrain.ActivePieceType &&
                             ticTacTwoBrain.PlayerPiecesPlacedCounter[ticTacTwoBrain.ActivePieceType] >= 2,
                "Coordinates must be within the bounds of the grid."
            )
            .AddExtraValidation(
                userInput => ticTacTwoBrain.GetGamePiece(userInput) == EGamePieceType.Empty &&
                             ticTacTwoBrain.PlayerPiecesPlacedCounter[ticTacTwoBrain.ActivePieceType] < 2 ||
                             ticTacTwoBrain.PlayerPiecesPlacedCounter[ticTacTwoBrain.ActivePieceType] >= 2,
                "Chosen coordinates must be empty."
            )
            .AddExtraValidation(
                userInput => ticTacTwoBrain.GetGamePiece(userInput) ==
                             (ticTacTwoBrain.ActivePieceType == EGamePieceType.X
                                 ? EGamePieceType.X
                                 : EGamePieceType.O) ||
                             ticTacTwoBrain.GetGamePiece(userInput) == EGamePieceType.Empty,
                "Chosen coordinates must not contain other player pieces."
            )
            .AddExtraInput("S", () => gameRepository.SaveGame(new SaveGame {
                    Name = DateTime.Now.ToString("yyyy-MM-ddTHH-mm-ss"),
                    GameConfig = gameConfiguration,
                    GamePieces = ticTacTwoBrain.Board,
                    ActivePieceType = ticTacTwoBrain.ActivePieceType,
                    GridStartPointX = ticTacTwoBrain.GridStartPoint.X,
                    GridStartPointY = ticTacTwoBrain.GridStartPoint.Y,
                }),
                "Save game.");
    if (ticTacTwoBrain.PlayerPiecesPlacedCounter[ticTacTwoBrain.ActivePieceType] >= 2) {
        AddGridMoveInput(inputHandler, new Vector2(1, 0), "R", "Move grid to right", ticTacTwoBrain);
        AddGridMoveInput(inputHandler, new Vector2(-1, 0), "L", "Move grid to Left", ticTacTwoBrain);
        AddGridMoveInput(inputHandler, new Vector2(0, -1), "U", "Move grid up", ticTacTwoBrain);
        AddGridMoveInput(inputHandler, new Vector2(0, 1), "D", "Move grid down", ticTacTwoBrain);
        AddGridMoveInput(inputHandler, new Vector2(1, -1), "UR", "Move grid to up-right", ticTacTwoBrain);
        AddGridMoveInput(inputHandler, new Vector2(-1, -1), "UL", "Move grid to up-left", ticTacTwoBrain);
        AddGridMoveInput(inputHandler, new Vector2(1, 1), "DR", "Move grid to down-right", ticTacTwoBrain);
        AddGridMoveInput(inputHandler, new Vector2(-1, 1), "DL", "Move grid to down-left", ticTacTwoBrain);
    }

    inputHandler.AddExtraInput("Q", () => isGameOver = true, "Quit");
    return inputHandler.ReadLine();
}

Vector2? GetSecondCoordinatesFromInput(TicTacTwoBrain ticTacTwoBrain) {
    return new InputHandler<Vector2>("Enter coordinates where you would like to move your button. e.g 1,1",
            new BoardCoordinateInputParser())
        .AddExtraValidation(
            userInput => userInput.X <= ticTacTwoBrain.GridEndPoint.X &&
                         userInput.X >= ticTacTwoBrain.GridStartPoint.X &&
                         userInput.Y <= ticTacTwoBrain.GridEndPoint.Y &&
                         userInput.Y >= ticTacTwoBrain.GridStartPoint.Y,
            "Coordinates must be within the bounds of the grid."
        )
        .AddExtraValidation(
            userInput => ticTacTwoBrain.GetGamePiece(userInput) == EGamePieceType.Empty,
            "Chosen coordinates must be empty.")
        .AddExtraInput("C", () => { }, "Cancel")
        .ReadLine();
}