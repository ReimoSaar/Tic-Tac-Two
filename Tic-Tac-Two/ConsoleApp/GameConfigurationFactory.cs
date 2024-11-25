using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using DAL;
using DAL.configRepository;
using Domain;
using Shared;

namespace Tic_Tac_Two;

public static class GameConfigurationFactory {

    public static GameConfiguration Create(IConfigRepository configRepository) {
        GameConfiguration gameConfiguration = null!;
        InputHandler<object> inputHandler = new InputHandler<object>("Choose a game mode.", null);
        List<string> configurationNames = configRepository.GetConfigurationNames();
        for (int i = 1; i <= configurationNames.Count; i++) {
            GameConfiguration configuration =
                configRepository.GetConfigurationByName(configurationNames[i - 1]);
            inputHandler.AddExtraInput(
                i.ToString(),
                () => { gameConfiguration = configuration; },
                configuration.Name
            );
        }

        inputHandler.AddExtraInput(
            "C",
            () => {
                string name = new InputHandler<string>(
                        "Enter game configuration name",
                        new StringInputParser()
                    )
                    .AddExtraValidation(
                        userInput => userInput.Trim().Length > 0,
                        "Name must not be empty."
                    )
                    .AddExtraValidation(
                        userInput => userInput.Trim().Length <= 128,
                        "Name length must be less or equal to 128 characters."
                    )
                    .AddExtraValidation(
                        userInput => {
                            List<string> configNames = configRepository.GetConfigurationNames();
                            return !configNames.Contains(userInput.Trim());
                        },
                        "Name must be unique"
                    )
                    .ReadLine()!;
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
                        $"Number must be smaller than {Math.Min(boardDim.X, boardDim.Y)}."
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
                gameConfiguration = new GameConfiguration {
                    Name = name,
                    BoardDimX = boardDim.X,
                    BoardDimY = boardDim.Y,
                    GridDimX = gridDim.X,
                    GridDimY = gridDim.Y,
                    MaximumPiecesForPlayer = maxGamePieces
                };

                new InputHandler<object>("Would you like to save this configuration?", null)
                    .AddExtraInput("Y", () => { configRepository.SaveConfiguration(gameConfiguration); }, "Yes")
                    .AddExtraInput("N", () => { }, "No")
                    .ReadLine();
            },
            "Custom tic-tac-two.").ReadLine();
        return gameConfiguration;
    }
}