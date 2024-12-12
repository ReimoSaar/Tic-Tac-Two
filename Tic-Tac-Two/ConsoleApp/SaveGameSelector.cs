using ConsoleInputHandler;
using DAL.gameRepository;
using Domain;
using Shared;

namespace Tic_Tac_Two;

public static class SaveGameSelector {
    public static SaveGame SelectSaveGame(IGameRepository gameRepository) {
        SaveGame selectedSaveGame = null!;
        var inputHandler = new InputHandler<object>("Select a save.", null);
        List<string> configurationNames = gameRepository.GetSaveGameNames();
        List<SaveGame> saveGames = configurationNames
            .Select(gameRepository.GetSaveGameByName)
            .Where(saveGame => saveGame.GameMode != GameMode.Multiplayer)
            .OrderBy(saveGame => saveGame.Id)
            .ToList();
        
        for (int i = 1; i <= saveGames.Count; i++) {
            SaveGame save = saveGames[i - 1];
            inputHandler.AddExtraInput(
                i.ToString(),
                () => { selectedSaveGame = save; },
                $"{save.GameConfiguration!.Name} {save.Name} {save.GameMode}"
            );
        }

        inputHandler.ReadLine();

        return selectedSaveGame;
    }
}