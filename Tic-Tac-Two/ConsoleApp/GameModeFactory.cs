using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using Shared;

namespace Tic_Tac_Two;

public class GameModeFactory {
    public static GameMode Create() {
        string selectedGameMode = null!;
        Dictionary<string, string> shortHandToGameMode = new() {
            ["S"] = nameof(GameMode.SinglePlayer),
            ["P"] = nameof(GameMode.PlayerVsAi),
            ["A"] = nameof(GameMode.AiVsAi),
        };
        InputHandler<object> inputHandler = new InputHandler<object>(
                $"Select a game mode: ({nameof(GameMode.SinglePlayer)}, {nameof(GameMode.PlayerVsAi)}, {nameof(GameMode.AiVsAi)}):",
               null
            );
        foreach (var entry in shortHandToGameMode) {
            inputHandler.AddExtraInput(entry.Key, () => selectedGameMode = entry.Value, entry.Value);
        }

        inputHandler.ReadLine();
        
        return Enum.Parse<GameMode>(selectedGameMode);
    }
}