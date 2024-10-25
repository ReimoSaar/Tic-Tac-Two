using ConsoleInputHandler;
using DAL;

namespace Tic_Tac_Two;

public static class SaveGameSelector {
    private static IGameRepository _gameRepository = new GameRepositoryJson();
    
    public static SaveGame SelectSaveGame() {
        SaveGame saveGame = default;
        var inputHandler = new InputHandler<object>("Select a save.", null);
        List<string> configurationNames = _gameRepository.GetSaveGameNames();
        for (int i = 1; i <= configurationNames.Count; i++) {
            SaveGame save = _gameRepository.GetSaveGameByName(configurationNames[i - 1]);
            inputHandler.AddExtraInput(
                i.ToString(),
                () => { saveGame = save; },
                save.Name
            );
        }

        inputHandler.ReadLine();

        return saveGame;
    }
}