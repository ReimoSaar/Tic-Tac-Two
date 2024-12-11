using DAL.gameRepository;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace WebApp.Pages.TicTacTwo;

public class JoinGame : AuthenticatedPageModel {
    private readonly IGameRepository _gameRepository;

    public JoinGame(IGameRepository gameRepository) {
        _gameRepository = gameRepository;
    }

    [BindProperty(SupportsGet = true)]
    public int SaveGameId { get; set; } = default!;

    public override async Task<IActionResult> OnGetAuthenticated() {
        SaveGame saveGame = _gameRepository.GetSaveGameById(SaveGameId);
        if (saveGame.GameMode == GameMode.Multiplayer) {
            if (saveGame.XUser == null) {
                saveGame.XUser = UserName;
                _gameRepository.SaveGame(saveGame);
            }
            else if (saveGame.OUser == null && saveGame.XUser != UserName) {
                saveGame.OUser = UserName;
                _gameRepository.SaveGame(saveGame);
            }
        }

        return RedirectToPage("./Index", new { userName = UserName, saveGameId = SaveGameId });
    }
}