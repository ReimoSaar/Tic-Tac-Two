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
    public WinResponse WinResponse = null!;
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
            GameConfig,
            SaveGame
        );
        WinResponse = TicTacTwoBrain.CalculateWin();
        if (TargetX != null && TargetY != null) {
            TicTacTwoBrain.MakeAMove(new Vector2(TargetX.Value, TargetY.Value), UserName);
            SaveGame.SavedGameState = TicTacTwoBrain.GetSavedGameState();
            SaveGame.Name = DateTime.Now.ToString("yyyy-MM-ddTHH-mm-ss");
            _gameRepository.SaveGame(SaveGame);
            return RedirectToPage(new { userName = UserName, saveGameId = SaveGameId });
        }

        return Page();
    }

    public bool AllPlayersJoined() {
        return SaveGame is { XUser: not null, OUser: not null };
    }

    public bool IsYourTurn() {
        if (SaveGame.SavedGameState == null || SaveGame.SavedGameState?.ActivePieceType == EGamePieceType.X) {
            return SaveGame.XUser == UserName;
        }

        if (SaveGame.SavedGameState?.ActivePieceType == EGamePieceType.O) {
            return SaveGame.OUser == UserName;
        }
        return false;
    }

    public string? GetActivePlayerUserName() {
        return TicTacTwoBrain.ActivePieceType == EGamePieceType.X ? SaveGame.XUser : SaveGame.OUser;
    }

    public bool IsSpectating() {
        return SaveGame.XUser != UserName && SaveGame.OUser != UserName;
    }

    public bool IsGameWon() {
        return WinResponse.XHasWon || WinResponse.OHasWon;
    }
}