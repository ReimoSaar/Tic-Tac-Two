namespace ConsoleInputHandler.inputParser;

public class IntegerInputParser : IInputParser<int> {
    
    public int Parse(string input) {
        return int.Parse(input);
    }
}