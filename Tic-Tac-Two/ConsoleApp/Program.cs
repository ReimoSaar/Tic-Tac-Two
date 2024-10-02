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
        "Both numbers must be greater or equal to 5"
    )
    .AddExtraValidation(
        userInput => userInput is {X: <= 100, Y: <= 100},
        "Both numbers must be smaller or equal to 100"
    )
    .ReadLine()!;
int gridDim = new InputHandler<int>(
        "Enter grid dimensions. e.g. 3",
        new IntegerInputParser()
    )
    .SetDefaultValue(3)
    .AddExtraValidation(
        userInput => userInput >= 3,
        "Number must be greater or equal to 3"
    )
    .AddExtraValidation(
        userInput => userInput <= Math.Min(boardDim.X, boardDim.Y) - 1,
        $"Grid must be smaller than {Math.Min(boardDim.X, boardDim.Y)}"
    )
    .ReadLine();

TicTacTwoBrain ticTacTwoBrain = new(boardDim, new Vector2(gridDim, gridDim));
ticTacTwoBrain.Play();