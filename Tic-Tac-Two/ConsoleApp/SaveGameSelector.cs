using ConsoleInputHandler;
using DAL;
using DAL.gameRepository;
using Domain;

namespace Tic_Tac_Two;

public static class SaveGameSelector {
    public static SaveGame SelectSaveGame(IGameRepository gameRepository) {
        SaveGame saveGame = null!;
        var inputHandler = new InputHandler<object>("Select a save.", null);
        List<string> configurationNames = gameRepository.GetSaveGameNames();
        for (int i = 1; i <= configurationNames.Count; i++) {
            SaveGame save = gameRepository.GetSaveGameByName(configurationNames[i - 1]);
            inputHandler.AddExtraInput(
                i.ToString(),
                () => { saveGame = save; },
                $"{save.GameConfiguration!.Name} {save.Name}"
            );
        }

        inputHandler.ReadLine();

        return saveGame;
    }
}