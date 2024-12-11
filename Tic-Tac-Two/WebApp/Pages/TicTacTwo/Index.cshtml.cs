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
    public WinResponse WinResponse = WinResponse.GameInProgress;

    public readonly Dictionary<string, Vector2> GridMoveDirections = new() {
        ["UL"] = new Vector2(-1, -1),
        ["U"] = new Vector2(0, -1),
        ["UR"] = new Vector2(1, -1),
        ["L"] = new Vector2(-1, 0),
        ["R"] = new Vector2(1, 0),
        ["DL"] = new Vector2(-1, 1),
        ["D"] = new Vector2(0, 1),
        ["DR"] = new Vector2(1, 1)
    };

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

    [BindProperty(SupportsGet = true)]
    public int? GridMoveX { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? GridMoveY { get; set; }

    public override async Task<IActionResult> OnGetAuthenticated() {
        SaveGame = _gameRepository.GetSaveGameById(SaveGameId);
        GameConfig = SaveGame.GameConfiguration!;
        TicTacTwoBrain = new TicTacTwoBrain(
            GameConfig,
            SaveGame
        );
        WinResponse = TicTacTwoBrain.CalculateWin();
        if (IsGameOver()) {
            return Page();
        }

        if (TicTacTwoBrain.IsBotTurn()) {
            TicTacTwoBrain.MakeMoveAsBot();
            SaveCurrentGame();
            if (TicTacTwoBrain.CalculateWin() != WinResponse.GameInProgress) {
                return RedirectToPage(new { userName = UserName, saveGameId = SaveGameId });
            }
            return Page();
        }

        if (GridMoveX != null && GridMoveY != null) {
            TicTacTwoBrain.MoveGrid(new Vector2(GridMoveX.Value, GridMoveY.Value), UserName);
            SaveCurrentGame();
            return RedirectToPage(new { userName = UserName, saveGameId = SaveGameId });
        }

        if (TargetX == null || TargetY == null) {
            return Page();
        }
        
        if (TicTacTwoBrain.GetGamePiece(new Vector2(TargetX.Value, TargetY.Value)) ==
            TicTacTwoBrain.ActivePieceType) {
            if (SourceX == TargetX.Value && SourceY == TargetY.Value) {
                return RedirectToPage(new { userName = UserName, saveGameId = SaveGameId });
            }

            return RedirectToPage(new {
                userName = UserName,
                saveGameId = SaveGameId,
                sourceX = TargetX.Value,
                SourceY = TargetY.Value
            });
        }
        if (SourceX != null && SourceY != null) {
            TicTacTwoBrain.MakeAMove(
                new Vector2(SourceX.Value, SourceY.Value),
                new Vector2(TargetX.Value, TargetY.Value),
                UserName
            );
        }
        else {
            TicTacTwoBrain.MakeAMove(
                new Vector2(TargetX.Value, TargetY.Value),
                UserName
            );
        }

        SaveCurrentGame();
        return RedirectToPage(new { userName = UserName, saveGameId = SaveGameId });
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
        return SaveGame.XUser != UserName && SaveGame.OUser != UserName && SaveGame.GameMode == GameMode.Multiplayer;
    }

    public bool IsGameOver() {
        return WinResponse != WinResponse.GameInProgress;
    }

    public Vector2? GetSelectedBoardTileCoords() {
        if (SourceX == null || SourceY == null) {
            return null;
        }

        return new Vector2(SourceX.Value, SourceY.Value);
    }

    private void SaveCurrentGame() {
        SaveGame.SavedGameState = TicTacTwoBrain.GetSavedGameState();
        SaveGame.Name = DateTime.Now.ToString("yyyy-MM-ddTHH-mm-ss");
        _gameRepository.SaveGame(SaveGame);
    }
}