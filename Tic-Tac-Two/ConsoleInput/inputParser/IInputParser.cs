namespace ConsoleInputHandler.inputParser;

public interface IInputParser<out T> {
    
    T Parse(string input);  
}