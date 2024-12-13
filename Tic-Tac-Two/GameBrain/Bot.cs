using Shared;

namespace GameBrain;

public class Bot {
    private static readonly Random Random = new();

    private readonly List<Vector2> _possibleGridMoveDirections = [
        new Vector2(-1, -1),
        new Vector2(0, -1),
        new Vector2(1, -1),
        new Vector2(-1, 0),
        new Vector2(1, 0),
        new Vector2(-1, 1),
        new Vector2(0, 1),
        new Vector2(1, 1)
    ];

    private readonly TicTacTwoBrain _ticTacTwoBrain;

    public Bot(TicTacTwoBrain ticTacTwoBrain) {
        _ticTacTwoBrain = ticTacTwoBrain;
    }

    public void MakeAMove() {
        List<Vector2> winningCoordinates = FindWinningCoordinates(_ticTacTwoBrain.ActivePieceType);
        List<Vector2> emptyBoardTileCoords = GetBoardTileCoords(EGamePieceType.Empty)
            .Where(coord => _ticTacTwoBrain.IsInGrid(coord))
            .ToList();
        if (winningCoordinates.Count > 0) {
            if (!_ticTacTwoBrain.IsMaximumGamePieceCountReached()) {
                _ticTacTwoBrain.MakeAMove(FindEmptyCoordinate(winningCoordinates));
                return;
            }

            List<Vector2> placedGamePieceCoords = GetBoardTileCoords(_ticTacTwoBrain.ActivePieceType);
            
            Vector2? moveableBoardTileCoord = placedGamePieceCoords.Find(coords =>
                winningCoordinates.Find(winCoords => winCoords.Equals(coords)) == null
            );
            if (moveableBoardTileCoord != null) {
                _ticTacTwoBrain.MakeAMove(moveableBoardTileCoord, FindEmptyCoordinate(winningCoordinates));
                return;
            }
        }

        if (emptyBoardTileCoords.Count > 0) {
            int randomEmptyBoardIndex = Random.Next(emptyBoardTileCoords.Count);
            Vector2 targetCoords = emptyBoardTileCoords[randomEmptyBoardIndex];
            if (!_ticTacTwoBrain.IsMaximumGamePieceCountReached()) {
                _ticTacTwoBrain.MakeAMove(targetCoords);
                return;
            }
            Vector2? placedGamePieceCoordOutsideGrid = GetBoardTileCoords(_ticTacTwoBrain.ActivePieceType)
                .FirstOrDefault(coords => !_ticTacTwoBrain.IsInGrid(coords));
            if (placedGamePieceCoordOutsideGrid != null) {
                _ticTacTwoBrain.MakeAMove(placedGamePieceCoordOutsideGrid, targetCoords);
                return;
            }
        }

        List<Vector2> possibleGridMoveDirections = _possibleGridMoveDirections
            .Where(direction => _ticTacTwoBrain.IsValidGridMove(direction))
            .ToList();
        int randomMoveIndex = Random.Next(possibleGridMoveDirections.Count);
        _ticTacTwoBrain.MoveGrid(possibleGridMoveDirections[randomMoveIndex]);
    }

    private List<Vector2> GetBoardTileCoords(EGamePieceType eGamePieceType) {
        List<Vector2> boardTiles = new List<Vector2>();
        for (int x = 0; x < _ticTacTwoBrain.Board.Length; x++) {
            for (int y = 0; y < _ticTacTwoBrain.Board[x].Length; y++) {
                if (_ticTacTwoBrain.Board[x][y] == eGamePieceType) {
                    boardTiles.Add(new Vector2(x, y));
                }
            }
        }

        return boardTiles;
    }

    private List<Vector2> FindWinningCoordinates(EGamePieceType gamePieceType) {
        Vector2 gridStartPoint = _ticTacTwoBrain.GridStartPoint;
        Vector2 gridDim = _ticTacTwoBrain.GridDim;
        List<List<Vector2>> targets = [];

        for (int x = 0; x < gridDim.X; x++) {
            List<Vector2> column = new List<Vector2>();
            for (int y = 0; y < gridDim.Y; y++) {
                column.Add(gridStartPoint + new Vector2(x, y));
            }

            targets.Add(column);
        }

        for (int y = 0; y < gridDim.Y; y++) {
            List<Vector2> row = [];
            for (int x = 0; x < gridDim.X; x++) {
                row.Add(gridStartPoint + new Vector2(x, y));
            }

            targets.Add(row);
        }

        if (gridDim.X == gridDim.Y) {
            List<Vector2> diagonal1 = [];
            List<Vector2> diagonal2 = [];
            for (int i = 0; i < gridDim.X; i++) {
                int subtractive = gridDim.X - 1;
                diagonal1.Add(gridStartPoint + new Vector2(i, i));
                diagonal2.Add(gridStartPoint + new Vector2(subtractive - i, i));
            }

            targets.Add(diagonal1);
            targets.Add(diagonal2);
        }

        List<List<Vector2>> winningRows = targets.Where(coordinates =>
                coordinates.Count(coordinate =>
                    _ticTacTwoBrain.GetGamePiece(coordinate) == EGamePieceType.Empty) == 1 &&
                coordinates.All(coordinate =>
                    _ticTacTwoBrain.GetGamePiece(coordinate) == EGamePieceType.Empty ||
                    _ticTacTwoBrain.GetGamePiece(coordinate) == gamePieceType)
            )
            .ToList();

        if (winningRows.Count > 0) {
            return winningRows[0];
        }

        return [];
    }

    private Vector2 FindEmptyCoordinate(List<Vector2> boardTileCoords) {
        return boardTileCoords.Find(coords =>
            _ticTacTwoBrain.GetGamePiece(coords) == EGamePieceType.Empty
        ) ?? throw new InvalidOperationException();
    }
}