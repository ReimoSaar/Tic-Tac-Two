using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using ConsoleUI;
using Shared;

namespace GameBrain;

public class TicTacTwoBrain {
    private readonly Vector2 _gridDim;
    private readonly EGamePieceType[,] _board = null!;
    private Vector2 _gridStartPoint;
    private EGamePieceType _activePieceType = EGamePieceType.X;
    private bool _xHasWon;
    private bool _oHasWon;

    private readonly Dictionary<EGamePieceType, int> _playerPiecesPlacedCounter = new() {
        {EGamePieceType.X, 0},
        {EGamePieceType.O, 0},
    };

    public EGamePieceType[,] Board {
        get {
            var board = new EGamePieceType[_board.GetLength(0), _board.GetLength(1)];
            for (var x = 0; x < _board.GetLength(0); x++) {
                for (var y = 0; y < _board.GetLength(1); y++) {
                    board[x, y] = _board[x, y];
                }
            }

            return board;
        }
        private init => _board = value;
    }

    public TicTacTwoBrain(Vector2 boardDim, Vector2 gridDim) {
        Board = CreateBoard(boardDim);
        _gridDim = gridDim;
        _gridStartPoint = CalculateGridStartPoint();
    }

    public bool IsInGrid(Vector2 gamePieceCoordinate) {
        var gridEndPoint = (_gridStartPoint + _gridDim);
        return _gridStartPoint.X <= gamePieceCoordinate.X && _gridStartPoint.Y <= gamePieceCoordinate.Y &&
               gridEndPoint.X > gamePieceCoordinate.X && gridEndPoint.Y > gamePieceCoordinate.Y;
    }

    public void Play() {
        var isGameOver = false;
        while (!isGameOver) {
            int maximumGamePieces = (int) float.Ceiling(_board.GetLength(0) * _board.GetLength(1) / 2.0f);
            BoardRenderer.Render(this);
            Console.WriteLine($"{_activePieceType.ToString()}'s turn.");
            InputHandler<Vector2> inputHandler =
                new InputHandler<Vector2>("Enter coordinates. e.g 1,1", new BoardCoordinateInputParser())
                    .AddExtraValidation(
                        userInput => _playerPiecesPlacedCounter[_activePieceType] < maximumGamePieces ||
                                     GetGamePiece(userInput) != EGamePieceType.Empty,
                        $"Pieces placed: {_playerPiecesPlacedCounter[_activePieceType]}/{maximumGamePieces}"
                    )
                    .AddExtraValidation(
                        userInput => userInput.X <= _board.GetLength(0) &&
                                     userInput.X >= 0 &&
                                     userInput.Y <= _board.GetLength(1) &&
                                     userInput.Y >= 0,
                        "Coordinates must be within the bounds of the board."
                    )
                    .AddExtraValidation(
                        userInput => GetGamePiece(userInput) == EGamePieceType.Empty &&
                                     _playerPiecesPlacedCounter[_activePieceType] < 2 ||
                                     _playerPiecesPlacedCounter[_activePieceType] >= 2,
                        "Chosen coordinates must be empty."
                    )
                    .AddExtraValidation(
                        userInput => GetGamePiece(userInput) ==
                                     (_activePieceType == EGamePieceType.X ? EGamePieceType.X : EGamePieceType.O) ||
                                     GetGamePiece(userInput) == EGamePieceType.Empty,
                        "Chosen coordinates must not contain other player pieces."
                    );
            if (_playerPiecesPlacedCounter[_activePieceType] >= 2) {
                AddGridMoveInput(inputHandler, new Vector2(1, 0), "R", "Move grid to right");
                AddGridMoveInput(inputHandler, new Vector2(-1, 0), "L", "Move grid to Left");
                AddGridMoveInput(inputHandler, new Vector2(0, -1), "U", "Move grid up");
                AddGridMoveInput(inputHandler, new Vector2(0, 1), "D", "Move grid down");
                AddGridMoveInput(inputHandler, new Vector2(1, -1), "UR", "Move grid to up-right");
                AddGridMoveInput(inputHandler, new Vector2(-1, -1), "UL", "Move grid to up-left");
                AddGridMoveInput(inputHandler, new Vector2(1, 1), "DR", "Move grid to down-right");
                AddGridMoveInput(inputHandler, new Vector2(-1, 1), "DL", "Move grid to down-left");
            }

            inputHandler.AddExtraInput("Q", () => isGameOver = true, "Quit");
            Vector2? coordinates = inputHandler.ReadLine();
            if (coordinates != null) {
                if (GetGamePiece(coordinates) == EGamePieceType.Empty) {
                    SetGamePiece(coordinates, _activePieceType);
                    SwitchGamePieceType();
                }
                else if (GetGamePiece(coordinates) == _activePieceType &&
                         _playerPiecesPlacedCounter[_activePieceType] >= 2) {
                    BoardRenderer.Render(this, coordinates);
                    Vector2? moveCoordinate =
                        new InputHandler<Vector2>("Enter coordinates where you would like to move your button. e.g 1,1",
                                new BoardCoordinateInputParser())
                            .AddExtraValidation(
                                userInput => userInput.X <= _board.GetLength(0) &&
                                             userInput.X >= 0 &&
                                             userInput.Y <= _board.GetLength(1) &&
                                             userInput.Y >= 0,
                                "Coordinates must be within the bounds of the board."
                            )
                            .AddExtraValidation(
                                userInput => GetGamePiece(userInput) == EGamePieceType.Empty,
                                "Chosen coordinates must be empty.")
                            .AddExtraInput("C", () => { }, "Cancel")
                            .ReadLine();
                    if (moveCoordinate == null) continue;
                    SetGamePiece(coordinates, EGamePieceType.Empty);
                    SetGamePiece(moveCoordinate, _activePieceType);
                    SwitchGamePieceType();
                }
            }

            if (!_xHasWon && !_oHasWon) {
                continue;
            }

            if (_xHasWon && _oHasWon) {
                Console.WriteLine("It's a tie!");
            }
            else if (_xHasWon) {
                Console.WriteLine("X has won the game!");
            }
            else if (_oHasWon) {
                Console.WriteLine("O has won the game!");
            }


            BoardRenderer.Render(this);
            isGameOver = true;
        }
    }

    private static EGamePieceType[,] CreateBoard(Vector2 boardDim) {
        var board = new EGamePieceType[boardDim.X, boardDim.Y];
        for (var x = 0; x < boardDim.X; x++) {
            for (var y = 0; y < boardDim.Y; y++) {
                board[x, y] = EGamePieceType.Empty;
            }
        }

        return board;
    }

    private void SetGamePiece(Vector2 gamePieceCoordinate, EGamePieceType gamePieceType) {
        if (gamePieceType != EGamePieceType.Empty) {
            _playerPiecesPlacedCounter[gamePieceType]++;
        }

        _board[gamePieceCoordinate.X, gamePieceCoordinate.Y] = gamePieceType;
    }

    private EGamePieceType GetGamePiece(Vector2 gamePieceCoordinate) {
        return _board[gamePieceCoordinate.X, gamePieceCoordinate.Y];
    }

    private void AddGridMoveInput(
        InputHandler<Vector2> inputHandler,
        Vector2 direction,
        string key,
        string description
    ) {
        var gridStartPosAfterMoving = _gridStartPoint + direction;
        var gridEndPosAfterMoving = _gridStartPoint + _gridDim + direction;
        if (gridStartPosAfterMoving.X >= 0 &&
            gridEndPosAfterMoving.X <= _board.GetLength(0) &&
            gridStartPosAfterMoving.Y >= 0 &&
            gridEndPosAfterMoving.Y <= _board.GetLength(1)) {
            inputHandler.AddExtraInput(key, () => {
                MoveGrid(direction);
                SwitchGamePieceType();
            }, description);
        }
    }

    private void SwitchGamePieceType() {
        _activePieceType = _activePieceType == EGamePieceType.X ? EGamePieceType.O : EGamePieceType.X;
        CalculateWin();
    }

    private void CalculateWin() {
        CalculateWinVertically();
        CalculateWinHorizontally();
        CalculateWinDiagonallyStartingUpLeft();
        CalculateWinDiagonallyStartingUpRight();
    }

    private void CalculateWinVertically() {
        var gridEndPoint = (_gridStartPoint + _gridDim);
        for (var x = _gridStartPoint.X; x < gridEndPoint.X; x++) {
            EGamePieceType firstPiece = GetGamePiece(new Vector2(x, _gridStartPoint.Y));
            if (firstPiece == EGamePieceType.Empty) {
                continue;
            }

            bool isAWin = true;
            for (var y = _gridStartPoint.Y + 1; y < gridEndPoint.Y; y++) {
                EGamePieceType activePiece = GetGamePiece(new Vector2(x, y));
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
        var gridEndPoint = (_gridStartPoint + _gridDim);
        for (var y = _gridStartPoint.Y; y < gridEndPoint.Y; y++) {
            EGamePieceType firstPiece = GetGamePiece(new Vector2(_gridStartPoint.X, y));
            if (firstPiece == EGamePieceType.Empty) {
                continue;
            }

            bool isAWin = true;
            for (var x = _gridStartPoint.X + 1; x < gridEndPoint.X; x++) {
                EGamePieceType activePiece = GetGamePiece(new Vector2(x, y));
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
        EGamePieceType firstPiece = GetGamePiece(new Vector2(_gridStartPoint.X, _gridStartPoint.Y));
        if (firstPiece == EGamePieceType.Empty) {
            return;
        }

        bool isAWin = true;
        for (int i = 1; i < _gridDim.X; i++) {
            EGamePieceType activePiece = GetGamePiece(new Vector2(_gridStartPoint.X + i, _gridStartPoint.Y + i));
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
        var gridEndPoint = (_gridStartPoint + _gridDim);
        EGamePieceType firstPiece = GetGamePiece(new Vector2(gridEndPoint.X - 1, _gridStartPoint.Y));
        if (firstPiece == EGamePieceType.Empty) {
            return;
        }

        bool isAWin = true;
        for (int i = 1; i < _gridDim.X; i++) {
            EGamePieceType activePiece = GetGamePiece(new Vector2(gridEndPoint.X - 1 - i, _gridStartPoint.Y + i));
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

    private void MoveGrid(Vector2 direction) {
        _gridStartPoint += direction;
    }

    private Vector2 CalculateGridStartPoint() {
        var boardGridSizeDiff = new Vector2(_board.GetLength(0), _board.GetLength(1)) - _gridDim;
        return boardGridSizeDiff / 2;
    }
}