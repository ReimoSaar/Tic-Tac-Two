using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using GameBrain;
using Shared;

Vector2 boardDim = new InputHandler<Vector2>(
        "Enter board dimensions. e.g. 5,5",
        new Vector2InputParser()
    )
    .SetDefaultValue(new Vector2(5, 5))
    .AddExtraValidation(
        userInput => userInput is {X: >= 5, Y: >= 5},
        "Both numbers must be greater or equal to 5."
    )
    .AddExtraValidation(
        userInput => userInput is {X: <= 100, Y: <= 100},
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

TicTacTwoBrain ticTacTwoBrain = new(boardDim, gridDim, maxGamePieces);
ticTacTwoBrain.Play();