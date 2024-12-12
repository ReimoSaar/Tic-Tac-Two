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
SaveGame saveGame;

while (true) {
    isGameOver = false;

    GameConfiguration gameConfiguration = null!;
    IGameRepository gameRepository = new GameRepositoryDb(ctx);
    // IGameRepository gameRepository = new GameRepositoryJson();
    IConfigRepository configRepository = new ConfigRepositoryDb(ctx);
    // IConfigRepository configRepository = new ConfigRepositoryJson();
    saveGame = null!;

    if (gameRepository.GetSaveGameNames().Count > 0) {
        new InputHandler<object>("What would you like to do?", null)
            .AddExtraInput("N", () => {
                    gameConfiguration = GameConfigurationFactory.Create(configRepository);
                    saveGame = GetNewSaveGame();
                },
                "New game.")
            .AddExtraInput("C", () => {
                saveGame = SaveGameSelector.SelectSaveGame(gameRepository);
                gameConfiguration = saveGame.GameConfiguration!;
            }, "Continue.")
            .ReadLine();
    }
    else {
        gameConfiguration = GameConfigurationFactory.Create(configRepository);
        saveGame = GetNewSaveGame();
    }

    TicTacTwoBrain ticTacTwoBrain = new(
        gameConfiguration,
        saveGame
    );

    while (!isGameOver) {
        BoardRenderer.Render(ticTacTwoBrain);
        WinResponse winResponse = ticTacTwoBrain.CalculateWin();

        if (winResponse == WinResponse.GameInProgress) {
            Console.WriteLine($"{ticTacTwoBrain.ActivePieceType}'s turn.");
            if (ticTacTwoBrain.IsBotTurn()) {
                Console.WriteLine($"Waiting for bot {ticTacTwoBrain.ActivePieceType.ToString()} to make a move...");
                Thread.Sleep(2000);
                ticTacTwoBrain.MakeMoveAsBot();
            }
            else {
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
                             ticTacTwoBrain.GetPlacedGamePiecesCount(ticTacTwoBrain.ActivePieceType) >= 2) {
                        BoardRenderer.Render(ticTacTwoBrain, coordinates);
                        Vector2? moveCoordinate = GetSecondCoordinatesFromInput(ticTacTwoBrain);
                        if (moveCoordinate == null) continue;
                        ticTacTwoBrain.MakeAMove(coordinates, moveCoordinate);
                    }
                }
            }
            continue;
        }

        if (winResponse == WinResponse.GameOver) {
            Console.WriteLine("Game over!");
        }
        else if (winResponse == WinResponse.Draw) {
            Console.WriteLine("It's a tie!");
        }
        else if (winResponse == WinResponse.XWon) {
            Console.WriteLine("X has won the game!");
        }
        else if (winResponse == WinResponse.OWon) {
            Console.WriteLine("O has won the game!");
        }
        isGameOver = true;
    }
}

void AddGridMoveInput(
    InputHandler<Vector2> inputHandler,
    Vector2 direction,
    string key,
    string description,
    TicTacTwoBrain ticTacTwoBrain
) {
    if (ticTacTwoBrain.IsValidGridMove(direction)) {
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
                userInput => ticTacTwoBrain.GetPlacedGamePiecesCount(ticTacTwoBrain.ActivePieceType) < maxGamePieces ||
                             ticTacTwoBrain.GetGamePiece(userInput) != EGamePieceType.Empty,
                $"Pieces placed: {ticTacTwoBrain.GetPlacedGamePiecesCount(ticTacTwoBrain.ActivePieceType)}/{maxGamePieces}"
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
                             ticTacTwoBrain.GetPlacedGamePiecesCount(ticTacTwoBrain.ActivePieceType) >= 2,
                "Coordinates must be within the bounds of the grid."
            )
            .AddExtraValidation(
                userInput => ticTacTwoBrain.GetGamePiece(userInput) == EGamePieceType.Empty &&
                             ticTacTwoBrain.GetPlacedGamePiecesCount(ticTacTwoBrain.ActivePieceType) < 2 ||
                             ticTacTwoBrain.IsMinimumGamePieceCountReached(),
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
            .AddExtraInput("S", () => {
                    saveGame.Name = DateTime.Now.ToString("yyyy-MM-ddTHH-mm-ss");
                    saveGame.GameConfiguration = gameConfiguration;

                    saveGame.SavedGameState = ticTacTwoBrain.GetSavedGameState();
                    gameRepository.SaveGame(saveGame);
                },
                "Save game.");
    AddGridMoveInput(inputHandler, new Vector2(1, 0), "R", "Move grid to right", ticTacTwoBrain);
    AddGridMoveInput(inputHandler, new Vector2(-1, 0), "L", "Move grid to Left", ticTacTwoBrain);
    AddGridMoveInput(inputHandler, new Vector2(0, -1), "U", "Move grid up", ticTacTwoBrain);
    AddGridMoveInput(inputHandler, new Vector2(0, 1), "D", "Move grid down", ticTacTwoBrain);
    AddGridMoveInput(inputHandler, new Vector2(1, -1), "UR", "Move grid to up-right", ticTacTwoBrain);
    AddGridMoveInput(inputHandler, new Vector2(-1, -1), "UL", "Move grid to up-left", ticTacTwoBrain);
    AddGridMoveInput(inputHandler, new Vector2(1, 1), "DR", "Move grid to down-right", ticTacTwoBrain);
    AddGridMoveInput(inputHandler, new Vector2(-1, 1), "DL", "Move grid to down-left", ticTacTwoBrain);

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

SaveGame GetNewSaveGame() {
    GameMode gameMode = GameModeFactory.Create();
    EPlayerPieceType firstPlayerType = PlayerPieceTypeFactory.Create();
    return new SaveGame {
        GameMode = gameMode,
        FirstPlayerType = firstPlayerType,
    };
}