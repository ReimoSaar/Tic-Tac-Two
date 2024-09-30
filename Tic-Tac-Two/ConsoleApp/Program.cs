using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using ConsoleUI;
using GameBrain;

Vector2 boardDim = new InputHandler<Vector2>(
        "Enter board dimensions",
        new Vector2InputParser()
    )
    .SetDefaultValue(new Vector2(5, 5))
    .AddExtraValidation(
        userInput => userInput is {X: >= 5, Y: >= 5},
        "Both numbers must be greater or equal to 5"
    )
    .ReadLine()!;
int gridDim = new InputHandler<int>(
        "Enter grid dimensions",
        new IntegerInputParser()
    )
    .SetDefaultValue(3)
    .AddExtraValidation(
        userInput => userInput >= 3,
        "Number must be greater or equal to 3"
    )
    .AddExtraValidation(
        userInput => userInput <= Math.Min(boardDim.X, boardDim.Y),
        $"Grid must be smaller than {Math.Min(boardDim.X, boardDim.Y)}"
    )
    .ReadLine();

TicTacTwoBrain ticTacTwoBrain = new(boardDim, new Vector2(gridDim, gridDim));
ticTacTwoBrain.Play();