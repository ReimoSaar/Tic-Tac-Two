using GameBrain;

namespace ConsoleInputHandler.inputParser;

public class Vector2InputParser : IInputParser<Vector2> {
    public Vector2 Parse(string input) {
        if (input.Count(c => c == ',') != 1) {
            throw new ApplicationException();
        }
        var vectorArray = input.Split(",");
        
        return new Vector2(int.Parse(vectorArray[0]), int.Parse(vectorArray[1]));
    }
}