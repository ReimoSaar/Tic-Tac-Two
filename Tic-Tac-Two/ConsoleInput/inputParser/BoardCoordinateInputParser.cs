using Shared;

namespace ConsoleInputHandler.inputParser;

public class BoardCoordinateInputParser : IInputParser<Vector2> {
    public Vector2 Parse(string input) {
        if (input.Count(c => c == ',') != 1) {
            throw new ApplicationException();
        }
        var vectorArray = input.Split(",");
        
        return new Vector2(int.Parse(vectorArray[1]), int.Parse(vectorArray[0])) - new Vector2(1, 1);
    }
}