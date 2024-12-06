using Domain;
using Shared;

namespace GameBrain;

public class WinCalculator {
    private readonly TicTacTwoBrain _ticTacTwoBrain;
    private readonly GameConfiguration _gameConfiguration;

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
        return new WinResponse(_xHasWon, _oHasWon);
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
}