using Domain;
using Shared;

namespace GameBrain;

public class TicTacTwoBrain {
    public EGamePieceType ActivePieceType { get; private set; } = EGamePieceType.X;

    public Vector2 GridStartPoint { get; private set; }

    private readonly Vector2 _gridDim;
    private readonly EGamePieceType[][] _board;
    public bool XHasWon { get; private set; }
    public bool OHasWon { get; private set; }
    public Vector2 GridEndPoint => GridStartPoint + _gridDim - new Vector2(1, 1);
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
        Vector2 boardDim,
        Vector2 gridDim,
        SavedGameState? savedGame
    ) {
        _gridDim = gridDim;
        if (savedGame != null) {
            _board = savedGame.GamePieces;
            GridStartPoint = savedGame.GridStartPoint;
            ActivePieceType = savedGame.ActivePieceType;
        }
        else {
            _board = CreateBoard(boardDim);
            GridStartPoint = CalculateGridStartPoint();
        }
    }

    public bool IsInGrid(Vector2 gamePieceCoordinate) {
        return GridStartPoint.X <= gamePieceCoordinate.X && GridStartPoint.Y <= gamePieceCoordinate.Y &&
               GridEndPoint.X >= gamePieceCoordinate.X && GridEndPoint.Y >= gamePieceCoordinate.Y;
    }

    public void MakeAMove(Vector2 newGamePieceCoordinate) {
        SetGamePiece(newGamePieceCoordinate, ActivePieceType);
        SwitchGamePieceType();
    }

    public void MakeAMove(Vector2 oldGamePieceCoordinate, Vector2 newGamePieceCoordinate) {
        SetGamePiece(oldGamePieceCoordinate, EGamePieceType.Empty);
        MakeAMove(newGamePieceCoordinate);
    }

    public EGamePieceType GetGamePiece(Vector2 gamePieceCoordinate) {
        return _board[gamePieceCoordinate.X][gamePieceCoordinate.Y];
    }

    public void MoveGrid(Vector2 direction) {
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

    private void SwitchGamePieceType() {
        CalculateWin();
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

    private void CalculateWin() {
        CalculateWinVertically();
        CalculateWinHorizontally();
        if (_gridDim.X == _gridDim.Y) {
            CalculateWinDiagonallyStartingUpLeft();
            CalculateWinDiagonallyStartingUpRight();
        }
    }

    private void CalculateWinVertically() {
        for (var x = GridStartPoint.X; x <= GridEndPoint.X; x++) {
            EGamePieceType firstPiece = GetGamePiece(new Vector2(x, GridStartPoint.Y));
            if (firstPiece == EGamePieceType.Empty) {
                continue;
            }

            bool isAWin = true;
            for (var y = GridStartPoint.Y + 1; y <= GridEndPoint.Y; y++) {
                EGamePieceType activePiece = GetGamePiece(new Vector2(x, y));
                if (firstPiece != activePiece) {
                    isAWin = false;
                }
            }

            if (!isAWin) continue;
            if (firstPiece == EGamePieceType.X) {
                XHasWon = true;
            }
            else {
                OHasWon = true;
            }
        }
    }

    private void CalculateWinHorizontally() {
        for (var y = GridStartPoint.Y; y <= GridEndPoint.Y; y++) {
            EGamePieceType firstPiece = GetGamePiece(new Vector2(GridStartPoint.X, y));
            if (firstPiece == EGamePieceType.Empty) {
                continue;
            }

            bool isAWin = true;
            for (var x = GridStartPoint.X + 1; x <= GridEndPoint.X; x++) {
                EGamePieceType activePiece = GetGamePiece(new Vector2(x, y));
                if (firstPiece != activePiece) {
                    isAWin = false;
                }
            }

            if (!isAWin) continue;
            if (firstPiece == EGamePieceType.X) {
                XHasWon = true;
            }
            else {
                OHasWon = true;
            }
        }
    }

    private void CalculateWinDiagonallyStartingUpLeft() {
        EGamePieceType firstPiece = GetGamePiece(new Vector2(GridStartPoint.X, GridStartPoint.Y));
        if (firstPiece == EGamePieceType.Empty) {
            return;
        }

        bool isAWin = true;
        for (int i = 1; i < _gridDim.X; i++) {
            EGamePieceType activePiece = GetGamePiece(new Vector2(GridStartPoint.X + i, GridStartPoint.Y + i));
            if (firstPiece != activePiece) {
                isAWin = false;
            }
        }

        if (!isAWin) return;
        if (firstPiece == EGamePieceType.X) {
            XHasWon = true;
        }
        else {
            OHasWon = true;
        }
    }

    private void CalculateWinDiagonallyStartingUpRight() {
        EGamePieceType firstPiece = GetGamePiece(new Vector2(GridEndPoint.X, GridStartPoint.Y));
        if (firstPiece == EGamePieceType.Empty) {
            return;
        }

        bool isAWin = true;
        for (int i = 1; i < _gridDim.X; i++) {
            EGamePieceType activePiece = GetGamePiece(new Vector2(GridEndPoint.X - i, GridStartPoint.Y + i));
            if (firstPiece != activePiece) {
                isAWin = false;
            }
        }

        if (!isAWin) return;
        if (firstPiece == EGamePieceType.X) {
            XHasWon = true;
        }
        else {
            OHasWon = true;
        }
    }

    private Vector2 CalculateGridStartPoint() {
        var boardGridSizeDiff = new Vector2(BoardSize.X, BoardSize.Y) - _gridDim;
        return boardGridSizeDiff / 2;
    }
}