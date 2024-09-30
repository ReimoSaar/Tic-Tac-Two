using ConsoleInputHandler;
using ConsoleInputHandler.inputParser;
using ConsoleUI;

namespace GameBrain;

public class TicTacTwoBrain {
    private readonly Vector2 _gridDim;
    private readonly EGamePieceType[,] _board = null!;
    private Vector2 _gridStartPoint;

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
        Board = CreateBoard(boardDim, gridDim);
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
            InputHandler<Vector2> inputHandler =
                new InputHandler<Vector2>("Enter coordinates. e.g 1,1", new Vector2InputParser())
                    .AddExtraValidation(
                        userInput => userInput.X <= _board.GetLength(0) && userInput.Y <= _board.GetLength(1),
                        "Coordinates must be within the bounds of the board"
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
            inputHandler.ReadLine();
        }
    }

    private static EGamePieceType[,] CreateBoard(Vector2 boardDim, Vector2 gridDim) {
        var board = new EGamePieceType[boardDim.X, boardDim.Y];
        for (var x = 0; x < boardDim.X; x++) {
            for (var y = 0; y < boardDim.Y; y++) {
                board[x, y] = EGamePieceType.Empty;
            }
        }

        return board;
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
            inputHandler.AddExtraInput(key, () => MoveGrid(direction), description);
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