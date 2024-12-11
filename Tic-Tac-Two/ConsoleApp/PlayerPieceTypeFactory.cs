using ConsoleInputHandler;
using GameBrain;
using Shared;

namespace Tic_Tac_Two;

public static class PlayerPieceTypeFactory {
    
    public static EPlayerPieceType Create() {
        string selectedFirstPlayerType = null!;
        Dictionary<string, string> shortHandToPlayerType = new() {
            ["X"] = nameof(EPlayerPieceType.X),
            ["O"] = nameof(EPlayerPieceType.O)
        };
        InputHandler<object> inputHandler = new InputHandler<object>(
            $"Select a starting player type: ({nameof(EPlayerPieceType.X)}, {nameof(EPlayerPieceType.O)}):",
            null
        );
        foreach (var entry in shortHandToPlayerType) {
            inputHandler.AddExtraInput(entry.Key, () => selectedFirstPlayerType = entry.Value, entry.Value);
        }

        inputHandler.ReadLine();
        
        return Enum.Parse<EPlayerPieceType>(selectedFirstPlayerType);
    }
}