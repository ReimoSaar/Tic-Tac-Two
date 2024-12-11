using Domain;
using Shared;

namespace GameBrain;

public class TicTacTwoBrain {
    public EGamePieceType ActivePieceType { get; private set; } = EGamePieceType.X;

    public Vector2 GridStartPoint { get; private set; }
    public readonly Vector2 GridDim;

    private readonly SaveGame _saveGame;
    private readonly GameConfiguration _gameConfiguration;
    private readonly EGamePieceType[][] _board;
    private readonly Bot _bot;
    
    public Vector2 GridEndPoint => GridStartPoint + GridDim - new Vector2(1, 1);
    public Vector2 BoardSize => new(_board.Length, _board[0].Length);

    public EGamePieceType[][] Board {
        get {
            var board = new EGamePieceType[BoardSize.X][];
            for (var x = 0; x < BoardSize.X; x++) {
                board[x] = new EGamePieceType[BoardSize.Y];
                for (var y = 0; y < BoardSize.Y; y++) {
                    board[x][y] = _board[x][y];
                }
            }

            return board;
        }
        private init => _board = value;
    }

    public TicTacTwoBrain(
        GameConfiguration gameConfiguration,
        SaveGame saveGame
    ) {
        _bot = new Bot(this);
        GridDim = new Vector2(gameConfiguration.GridDimX, gameConfiguration.GridDimY);
        _gameConfiguration = gameConfiguration;
        _saveGame = saveGame;
        if (saveGame.SavedGameState != null) {
            _board = saveGame.SavedGameState.GamePieces;
            GridStartPoint = saveGame.SavedGameState.GridStartPoint;
            ActivePieceType = saveGame.SavedGameState.ActivePieceType;
        }
        else {
            Vector2 boardDim = new Vector2(gameConfiguration.BoardDimX, gameConfiguration.BoardDimY);
            _board = CreateBoard(boardDim);
            GridStartPoint = CalculateGridStartPoint();
        }
        
        if (GetPlacedGamePiecesCount(EGamePieceType.X) == 0 && GetPlacedGamePiecesCount(EGamePieceType.O) == 0) {
            ActivePieceType = Enum.Parse<EGamePieceType>(saveGame.FirstPlayerType.ToString());
        }
    }

    public bool IsInGrid(Vector2 gamePieceCoordinate) {
        return GridStartPoint.X <= gamePieceCoordinate.X && GridStartPoint.Y <= gamePieceCoordinate.Y &&
               GridEndPoint.X >= gamePieceCoordinate.X && GridEndPoint.Y >= gamePieceCoordinate.Y;
    }

    public void MakeAMove(Vector2 newGamePieceCoordinate, string? userName = null, bool replacePiece = false) {
        ValidateUsername(userName);
        if (GetGamePiece(newGamePieceCoordinate) != EGamePieceType.Empty ||
            replacePiece == false && IsMaximumGamePieceCountReached() ||
            !IsInGrid(newGamePieceCoordinate)) {
            throw new Exception("Cannot make a move on a game board.");
        }

        SetGamePiece(newGamePieceCoordinate, ActivePieceType);
        SwitchGamePieceType();
    }

    public void MakeAMove(Vector2 oldGamePieceCoordinate, Vector2 newGamePieceCoordinate, string? userName = null) {
        if (!IsMinimumGamePieceCountReached()) {
            throw new Exception("Not enough game pieces placed.");
        }
        if (GetGamePiece(oldGamePieceCoordinate) != ActivePieceType) {
            throw new Exception("Invalid old game piece coordinate.");
        }
        MakeAMove(newGamePieceCoordinate, userName, true);
        SetGamePiece(oldGamePieceCoordinate, EGamePieceType.Empty);
    }

    public void MoveGrid(Vector2 direction, string? userName = null) {
        if (!IsValidGridMove(direction)) {
            throw new Exception("Invalid grid move direction.");
        }

        ValidateUsername(userName);
        GridStartPoint += direction;
        SwitchGamePieceType();
    }

    public int GetPlacedGamePiecesCount(EGamePieceType gamePieceType) {
        int count = 0;
        for (var x = 0; x < _board.Length; x++) {
            for (var y = 0; y < _board[x].Length; y++) {
                if (gamePieceType == _board[x][y]) {
                    count++;
                }
            }
        }

        return count;
    }

    public SavedGameState GetSavedGameState() {
        return new SavedGameState(
            GamePieces: Board,
            ActivePieceType: ActivePieceType,
            GridStartPoint: GridStartPoint
        );
    }

    public WinResponse CalculateWin() {
        return new WinCalculator(this, _gameConfiguration).CalculateWin();
    }

    public bool IsValidGridMove(Vector2 direction) {
        var gridStartPosAfterMoving = GridStartPoint + direction;
        var gridEndPosAfterMoving = GridEndPoint + direction;
        return GetPlacedGamePiecesCount(ActivePieceType) >= 2 &&
               gridStartPosAfterMoving.X >= 0 &&
               gridEndPosAfterMoving.X < BoardSize.X &&
               gridStartPosAfterMoving.Y >= 0 &&
               gridEndPosAfterMoving.Y < BoardSize.Y;
    }
    
    public bool IsMaximumGamePieceCountReached() {
        return GetPlacedGamePiecesCount(ActivePieceType) >= _gameConfiguration.MaximumPiecesForPlayer;
    }
    
    public bool IsMinimumGamePieceCountReached() {
        return GetPlacedGamePiecesCount(ActivePieceType) >= 2;
    }
    
    public EGamePieceType GetGamePiece(Vector2 gamePieceCoordinate) {
        return _board[gamePieceCoordinate.X][gamePieceCoordinate.Y];
    }

    public bool IsBotTurn() {
        return _saveGame.GameMode == GameMode.PlayerVsAi && ActivePieceType == EGamePieceType.O ||
               _saveGame.GameMode == GameMode.AiVsAi;
    }

    public void MakeMoveAsBot() {
        _bot.MakeAMove();
    }

    private void SwitchGamePieceType() {
        ActivePieceType = ActivePieceType == EGamePieceType.X ? EGamePieceType.O : EGamePieceType.X;
    }

    private void SetGamePiece(Vector2 gamePieceCoordinate, EGamePieceType gamePieceType) {
        _board[gamePieceCoordinate.X][gamePieceCoordinate.Y] = gamePieceType;
    }

    private EGamePieceType[][] CreateBoard(Vector2 boardDim) {
        var board = new EGamePieceType[boardDim.X][];
        for (var x = 0; x < boardDim.X; x++) {
            board[x] = new EGamePieceType[boardDim.Y];
            for (var y = 0; y < boardDim.Y; y++) {
                board[x][y] = EGamePieceType.Empty;
            }
        }

        return board;
    }

    private Vector2 CalculateGridStartPoint() {
        var boardGridSizeDiff = new Vector2(BoardSize.X, BoardSize.Y) - GridDim;
        return boardGridSizeDiff / 2;
    }

    private void ValidateUsername(string? username) {
        if (_saveGame.GameMode != GameMode.Multiplayer) {
            return;
        }

        string targetUserName = null!;
        if (ActivePieceType == EGamePieceType.X) {
            targetUserName = _saveGame.XUser!;
        }
        else if (ActivePieceType == EGamePieceType.O) {
            targetUserName = _saveGame.OUser!;
        }

        if (targetUserName != username) {
            throw new Exception($"Invalid username: {username}");
        }
    }
}