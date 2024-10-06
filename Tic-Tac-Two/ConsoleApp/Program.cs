using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using ConsoleUI;
using GameBrain;
using Shared;

bool isGameOver;

while (true) {
    isGameOver = false;

    GameConfiguration gameConfiguration = GetGameConfiguration();

    TicTacTwoBrain ticTacTwoBrain = new(
        gameConfiguration.BoardDim,
        gameConfiguration.GridDim,
        gameConfiguration.MaximumPiecesForPlayer
    );

    while (!isGameOver) {
        BoardRenderer.Render(ticTacTwoBrain);
        Console.WriteLine($"{ticTacTwoBrain.ActivePieceType}'s turn.");
        Vector2? coordinates = GetFirstCoordinatesFromInput(
            ticTacTwoBrain,
            gameConfiguration.MaximumPiecesForPlayer,
            gameConfiguration.BoardDim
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
        gridEndPosAfterMoving.X < ticTacTwoBrain.Board.GetLength(0) &&
        gridStartPosAfterMoving.Y >= 0 &&
        gridEndPosAfterMoving.Y < ticTacTwoBrain.Board.GetLength(1)) {
        inputHandler.AddExtraInput(key, () => { ticTacTwoBrain.MoveGrid(direction); }, description);
    }
}

Vector2? GetFirstCoordinatesFromInput(TicTacTwoBrain ticTacTwoBrain, int maxGamePieces, Vector2 boardDim) {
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
            );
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

GameConfiguration GetGameConfiguration() {
    GameConfiguration gameConfiguration = default;
    new InputHandler<object>("Choose a game mode.", null)
        .AddExtraInput("A",
            () => { gameConfiguration = new GameConfiguration(new Vector2(3, 3), new Vector2(3, 3), 5); },
            "Classic tic-tac-toe.")
        .AddExtraInput("B",
            () => { gameConfiguration = new GameConfiguration(new Vector2(5, 5), new Vector2(3, 3), 4); },
            "Classic tic-tac-two.")
        .AddExtraInput("C",
            () => {
                Vector2 boardDim = new InputHandler<Vector2>(
                        "Enter board dimensions. e.g. 5,5",
                        new Vector2InputParser()
                    )
                    .SetDefaultValue(new Vector2(5, 5))
                    .AddExtraValidation(
                        userInput => userInput is { X: >= 5, Y: >= 5 },
                        "Both numbers must be greater or equal to 5."
                    )
                    .AddExtraValidation(
                        userInput => userInput is { X: <= 100, Y: <= 100 },
                        "Both numbers must be smaller or equal to 100."
                    )
                    .ReadLine()!;
                Vector2 gridDim = new InputHandler<Vector2>(
                        "Enter grid dimensions. e.g. 3",
                        new Vector2InputParser()
                    )
                    .SetDefaultValue(new Vector2(3, 3))
                    .AddExtraValidation(
                        userInput => userInput is { X: >= 3, Y: >= 3 },
                        "Number must be greater or equal to 3."
                    )
                    .AddExtraValidation(
                        userInput => {
                            int maxGridSize = Math.Min(boardDim.X, boardDim.Y) - 1;
                            return userInput.X <= maxGridSize && userInput.Y <= maxGridSize;
                        },
                        $"Grid must be smaller than {Math.Min(boardDim.X, boardDim.Y)}."
                    )
                    .ReadLine()!;
                int maxGamePieces = new InputHandler<int>(
                        "Enter maximum number of game pieces.",
                        new IntegerInputParser()
                    )
                    .SetDefaultValue(gridDim.X * gridDim.Y / 2)
                    .AddExtraValidation(
                        userInput => userInput >= Math.Min(gridDim.X, gridDim.Y),
                        $"Number must be greater or equal to {Math.Min(gridDim.X, gridDim.Y)}."
                    )
                    .ReadLine();
                gameConfiguration = new GameConfiguration(boardDim, gridDim, maxGamePieces);
            },
            "Custom tic-tac-two.").ReadLine();
    return gameConfiguration;
}