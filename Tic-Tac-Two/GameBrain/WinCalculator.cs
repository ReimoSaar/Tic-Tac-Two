using Domain;
using Shared;

namespace GameBrain;

public class WinCalculator {
    private readonly TicTacTwoBrain _ticTacTwoBrain;
    private readonly GameConfiguration _gameConfiguration;

    private readonly List<Vector2> _possibleGridMoveDirections = [
        new(-1, -1),
        new(0, -1),
        new(1, -1),
        new(-1, 0),
        new(1, 0),
        new(-1, 1),
        new(0, 1),
        new(1, 1)
    ];

    private bool _xHasWon;
    private bool _oHasWon;

    public WinCalculator(TicTacTwoBrain ticTacTwoBrain, GameConfiguration gameConfiguration) {
        _ticTacTwoBrain = ticTacTwoBrain;
        _gameConfiguration = gameConfiguration;
    }

    public WinResponse CalculateWin() {
        CalculateWinVertically();
        CalculateWinHorizontally();
        if (_gameConfiguration.GridDimX == _gameConfiguration.GridDimY) {
            CalculateWinDiagonallyStartingUpLeft();
            CalculateWinDiagonallyStartingUpRight();
        }

        if (_xHasWon && _oHasWon) {
            return WinResponse.Draw;
        }

        if (_xHasWon) {
            return WinResponse.XWon;
        }

        if (_oHasWon) {
            return WinResponse.OWon;
        }
        
        if (!AnyMoveAvailable()) {
            return WinResponse.GameOver;
        }

        return WinResponse.GameInProgress;
    }

    private void CalculateWinVertically() {
        for (var x = _ticTacTwoBrain.GridStartPoint.X; x <= _ticTacTwoBrain.GridEndPoint.X; x++) {
            EGamePieceType firstPiece = _ticTacTwoBrain.GetGamePiece(new Vector2(x, _ticTacTwoBrain.GridStartPoint.Y));
            if (firstPiece == EGamePieceType.Empty) {
                continue;
            }

            bool isAWin = true;
            for (var y = _ticTacTwoBrain.GridStartPoint.Y + 1; y <= _ticTacTwoBrain.GridEndPoint.Y; y++) {
                EGamePieceType activePiece = _ticTacTwoBrain.GetGamePiece(new Vector2(x, y));
                if (firstPiece != activePiece) {
                    isAWin = false;
                }
            }

            if (!isAWin) continue;
            if (firstPiece == EGamePieceType.X) {
                _xHasWon = true;
            }
            else {
                _oHasWon = true;
            }
        }
    }

    private void CalculateWinHorizontally() {
        for (var y = _ticTacTwoBrain.GridStartPoint.Y; y <= _ticTacTwoBrain.GridEndPoint.Y; y++) {
            EGamePieceType firstPiece = _ticTacTwoBrain.GetGamePiece(new Vector2(_ticTacTwoBrain.GridStartPoint.X, y));
            if (firstPiece == EGamePieceType.Empty) {
                continue;
            }

            bool isAWin = true;
            for (var x = _ticTacTwoBrain.GridStartPoint.X + 1; x <= _ticTacTwoBrain.GridEndPoint.X; x++) {
                EGamePieceType activePiece = _ticTacTwoBrain.GetGamePiece(new Vector2(x, y));
                if (firstPiece != activePiece) {
                    isAWin = false;
                }
            }

            if (!isAWin) continue;
            if (firstPiece == EGamePieceType.X) {
                _xHasWon = true;
            }
            else {
                _oHasWon = true;
            }
        }
    }

    private void CalculateWinDiagonallyStartingUpLeft() {
        EGamePieceType firstPiece = _ticTacTwoBrain.GetGamePiece(new Vector2(
            _ticTacTwoBrain.GridStartPoint.X,
            _ticTacTwoBrain.GridStartPoint.Y
        ));
        if (firstPiece == EGamePieceType.Empty) {
            return;
        }

        bool isAWin = true;
        for (int i = 1; i < _gameConfiguration.GridDimX; i++) {
            EGamePieceType activePiece = _ticTacTwoBrain.GetGamePiece(new Vector2(
                _ticTacTwoBrain.GridStartPoint.X + i,
                _ticTacTwoBrain.GridStartPoint.Y + i
            ));
            if (firstPiece != activePiece) {
                isAWin = false;
            }
        }

        if (!isAWin) return;
        if (firstPiece == EGamePieceType.X) {
            _xHasWon = true;
        }
        else {
            _oHasWon = true;
        }
    }

    private void CalculateWinDiagonallyStartingUpRight() {
        EGamePieceType firstPiece = _ticTacTwoBrain.GetGamePiece(new Vector2(
            _ticTacTwoBrain.GridEndPoint.X,
            _ticTacTwoBrain.GridStartPoint.Y
        ));
        if (firstPiece == EGamePieceType.Empty) {
            return;
        }

        bool isAWin = true;
        for (int i = 1; i < _gameConfiguration.GridDimX; i++) {
            EGamePieceType activePiece = _ticTacTwoBrain.GetGamePiece(new Vector2(
                _ticTacTwoBrain.GridEndPoint.X - i,
                _ticTacTwoBrain.GridStartPoint.Y + i
            ));
            if (firstPiece != activePiece) {
                isAWin = false;
            }
        }

        if (!isAWin) return;
        if (firstPiece == EGamePieceType.X) {
            _xHasWon = true;
        }
        else {
            _oHasWon = true;
        }
    }

    private bool AnyMoveAvailable() {
        List<Vector2> boardTiles = new List<Vector2>();
        for (int x = 0; x < _ticTacTwoBrain.Board.Length; x++) {
            for (int y = 0; y < _ticTacTwoBrain.Board[x].Length; y++) {
                if (_ticTacTwoBrain.Board[x][y] == EGamePieceType.Empty) {
                    return true;
                }
            }
        }

        return _possibleGridMoveDirections.Any(possibleGridMoveDirection =>
            _ticTacTwoBrain.IsValidGridMove(possibleGridMoveDirection)
        );
    }
}