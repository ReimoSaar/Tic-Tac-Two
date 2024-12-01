using DAL.gameRepository;
using Domain;
using GameBrain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shared;

namespace WebApp.Pages.TicTacTwo;

public class Index : AuthenticatedPageModel {
    public TicTacTwoBrain TicTacTwoBrain = null!;
    public SaveGame SaveGame = null!;
    public GameConfiguration GameConfig = null!;
    private IGameRepository _gameRepository;

    public Index(IGameRepository gameRepository) {
        _gameRepository = gameRepository;
    }

    [BindProperty(SupportsGet = true)]
    public int SaveGameId { get; set; } = default!;
    
    [BindProperty(SupportsGet = true)]
    public int? TargetX { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public int? TargetY { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public int? SourceX { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public int? SourceY { get; set; }

    public override async Task<IActionResult> OnGetAuthenticated() {
        SaveGame = _gameRepository.GetSaveGameById(SaveGameId);
        GameConfig = SaveGame.GameConfiguration!;
        TicTacTwoBrain = new TicTacTwoBrain(
            new Vector2(GameConfig.BoardDimX, GameConfig.BoardDimY),
            new Vector2(GameConfig.GridDimX, GameConfig.GridDimY),
            SaveGame.SavedGameState
        );
        if (TargetX != null && TargetY != null) {
            TicTacTwoBrain.MakeAMove(new Vector2(TargetX.Value, TargetY.Value));
            SaveGame.SavedGameState =  TicTacTwoBrain.GetSavedGameState();
            SaveGame.Name = DateTime.Now.ToString("yyyy-MM-ddTHH-mm-ss");
            _gameRepository.SaveGame(SaveGame);
            return RedirectToPage(new { userName = UserName, saveGameId = SaveGameId });
        }
        return Page();
    }
}