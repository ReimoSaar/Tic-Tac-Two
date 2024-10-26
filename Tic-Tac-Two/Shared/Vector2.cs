using System.ComponentModel.DataAnnotations.Schema;

namespace Shared;

[ComplexType]
public class Vector2(int x, int y) {
    public int X { get; private set; } = x;
    public int Y { get; private set; } = y;

    public override string ToString() {
        return $"{X},{Y}";
    }

    public bool Equals(Vector2 other) {
        return X == other.X && Y == other.Y;
    }

    public static Vector2 operator +(Vector2 vector21, Vector2 vector22) {
        return new Vector2(vector21.X + vector22.X, vector21.Y + vector22.Y);
    }

    public static Vector2 operator -(Vector2 vector21, Vector2 vector22) {
        return new Vector2(vector21.X - vector22.X, vector21.Y - vector22.Y);
    }
    
    public static Vector2 operator /(Vector2 vector21, int constant) {
        return new Vector2(vector21.X / constant, vector21.Y / constant);
    }
}