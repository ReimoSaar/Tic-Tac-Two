using System.Numerics;
using GameBrain;
using Shared;
using Vector2 = Shared.Vector2;

namespace ConsoleUI;

public static class BoardRenderer {
    
    public static void Render(TicTacTwoBrain ticTacTwoBrain, Vector2? highlightedCoordinate = null) {
        var board = ticTacTwoBrain.Board;
        Console.Write("   ");
        for (var x = 0; x < ticTacTwoBrain.BoardSize.X; x++) {
            RenderCoordinate((x + 1).ToString());
            Console.Write(" ");
        }
        Console.WriteLine();

        for (var y = 0; y < ticTacTwoBrain.BoardSize.Y; y++) {
            RenderCoordinate((y + 1).ToString());
            for (var x = 0; x < ticTacTwoBrain.BoardSize.X; x++) {
                RenderGamePiece(ticTacTwoBrain, board[x][y], new Vector2(x, y), highlightedCoordinate);
                if (x < ticTacTwoBrain.BoardSize.X - 1) {
                    Console.Write("|");
                }
            }

            Console.WriteLine();
            for (var x = 0; x < ticTacTwoBrain.BoardSize.X; x++) {
                if (y >= ticTacTwoBrain.BoardSize.Y - 1) {
                    continue;
                }

                if (x == 0) {
                    Console.Write("   ");
                }

                Console.Write("---");
                if (x < ticTacTwoBrain.BoardSize.X - 1) {
                    Console.Write("+");
                }
            }

            Console.WriteLine();
        }
    }

    private static void RenderGamePiece(
        TicTacTwoBrain ticTacTwoBrain,
        EGamePieceType gamePieceType,
        Vector2 gamePieceCoordinate,
        Vector2? highlightedCoordinate
        ) {
        var gamePiece = gamePieceType switch {
            EGamePieceType.Empty => " ",
            EGamePieceType.X => "X",
            EGamePieceType.O => "O",
            _ => throw new ApplicationException(
                $"Game piece type rendering not specified for given piece: {gamePieceType}")
        };
        if (highlightedCoordinate != null && gamePieceCoordinate.Equals(highlightedCoordinate)) {
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.ForegroundColor = ConsoleColor.White;
        } else if (ticTacTwoBrain.IsInGrid(gamePieceCoordinate)) {
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.ForegroundColor = ConsoleColor.White;
        }
        Console.Write($" {gamePiece} ");
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.Gray;
    }

    private static void RenderCoordinate(string coordinate) {
        var widenedCoordinate = coordinate.Length switch {
            1 => $" {coordinate} ",
            2 => $"{coordinate} ",
            3 => $"{coordinate}",
            _ => throw new ApplicationException($"Invalid coordinate given: {coordinate}")
        };
        Console.Write($"{widenedCoordinate}");
    }
}