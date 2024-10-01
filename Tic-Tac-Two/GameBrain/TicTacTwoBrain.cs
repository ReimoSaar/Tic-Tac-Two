using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using ConsoleUI;

namespace GameBrain;

public class TicTacTwoBrain {
    private readonly Vector2 _gridDim;
    private readonly EGamePieceType[,] _board = null!;
    private Vector2 _gridStartPoint;
    private EGamePieceType _activePieceType = EGamePieceType.X;

    private Dictionary<EGamePieceType, int> _playerPiecesPlacedCounter = new() {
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
            BoardRenderer.Render(this);
            Console.WriteLine($"{_activePieceType.ToString()}'s turn.");
            InputHandler<Vector2> inputHandler =
                new InputHandler<Vector2>("Enter coordinates. e.g 1,1", new Vector2InputParser())
                    .AddExtraValidation(
                        userInput => userInput.X <= _board.GetLength(0) + 1 &&
                                     userInput.X >= 1 &&
                                     userInput.Y <= _board.GetLength(1) + 1 &&
                                     userInput.Y >= 1,
                        "Coordinates must be within the bounds of the board."
                    )
                    .AddExtraValidation(
                        userInput => GetGamePiece(userInput - new Vector2(1, 1)) == EGamePieceType.Empty &&
                                     _playerPiecesPlacedCounter[_activePieceType] < 2 ||
                                     _playerPiecesPlacedCounter[_activePieceType] >= 2,
                        "Chosen coordinates must be empty."
                    )
                    .AddExtraValidation(
                        userInput => GetGamePiece(userInput - new Vector2(1, 1)) ==
                                     (_activePieceType == EGamePieceType.X ? EGamePieceType.X : EGamePieceType.O) ||
                                     GetGamePiece(userInput - new Vector2(1, 1)) == EGamePieceType.Empty,
                        "Chosen coordinates must not contain other player pieces."
                    );
            AddGridMoveInput(inputHandler, new Vector2(1, 0), "R", "Move grid to right");
            AddGridMoveInput(inputHandler, new Vector2(-1, 0), "L", "Move grid to Left");
            AddGridMoveInput(inputHandler, new Vector2(0, -1), "U", "Move grid up");
            AddGridMoveInput(inputHandler, new Vector2(0, 1), "D", "Move grid down");
            AddGridMoveInput(inputHandler, new Vector2(1, -1), "UR", "Move grid to up-right");
            AddGridMoveInput(inputHandler, new Vector2(-1, -1), "UL", "Move grid to up-left");
            AddGridMoveInput(inputHandler, new Vector2(1, 1), "DR", "Move grid to down-right");
            AddGridMoveInput(inputHandler, new Vector2(-1, 1), "DL", "Move grid to down-left");
            inputHandler.AddExtraInput("Q", () => isGameOver = true, "Quit");
            Vector2? coordinates = inputHandler.ReadLine();
            if (coordinates != null) {
                var actualCoordinates = coordinates - new Vector2(1, 1);
                if (GetGamePiece(actualCoordinates) == EGamePieceType.Empty) {
                    SetGamePiece(actualCoordinates, _activePieceType);
                    SwitchGamePieceType();
                }
                else if (GetGamePiece(actualCoordinates) == _activePieceType &&
                         _playerPiecesPlacedCounter[_activePieceType] >= 2) {
                    BoardRenderer.Render(this, actualCoordinates);
                    Vector2? moveCoordinate =
                        new InputHandler<Vector2>("Enter coordinates where you would like to move your button. e.g 1,1",
                                new Vector2InputParser())
                            .AddExtraValidation(
                                userInput => userInput.X <= _board.GetLength(0) + 1 &&
                                             userInput.X >= 1 &&
                                             userInput.Y <= _board.GetLength(1) + 1 &&
                                             userInput.Y >= 1,
                                "Coordinates must be within the bounds of the board."
                            )
                            .AddExtraValidation(
                                userInput => GetGamePiece(userInput - new Vector2(1, 1)) == EGamePieceType.Empty,
                                "Chosen coordinates must be empty.")
                            .AddExtraInput("C", () => { }, "Cancel")
                            .ReadLine();
                    if (moveCoordinate == null) continue;
                    var actualMoveCoordinates = moveCoordinate - new Vector2(1, 1);
                    SetGamePiece(actualCoordinates, EGamePieceType.Empty);
                    SetGamePiece(actualMoveCoordinates, _activePieceType);
                    SwitchGamePieceType();
                }
            }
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
            SwitchGamePieceType();
            inputHandler.AddExtraInput(key, () => MoveGrid(direction), description);
        }
    }

    private void SwitchGamePieceType() {
        _activePieceType = _activePieceType == EGamePieceType.X ? EGamePieceType.O : EGamePieceType.X;
    }

    private void MoveGrid(Vector2 direction) {
        _gridStartPoint += direction;
    }

    private Vector2 CalculateGridStartPoint() {
        var boardGridSizeDiff = new Vector2(_board.GetLength(0), _board.GetLength(1)) - _gridDim;
        return boardGridSizeDiff / 2;
    }
}