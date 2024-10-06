using ConsoleInputHandler.inputParser;

namespace ConsoleInputHandler;

public class InputHandler<T>(
    string todoText,
    IInputParser<T>? inputParser
) {
    private T? _defaultValue;
    private readonly Dictionary<Func<T, bool>, string> _extraValidations = [];

    private readonly Dictionary<string, Tuple<Action, string>> _extraInputs = new() {
        { "E", new Tuple<Action, string>(() => Environment.Exit(1), "Exit game") }
    };

    public InputHandler<T> SetDefaultValue(T defaultValue) {
        _defaultValue = defaultValue;
        return this;
    }

    public InputHandler<T> AddExtraValidation(Func<T, bool> extraValidation, string validationText) {
        _extraValidations.Add(extraValidation, validationText);
        return this;
    }

    public InputHandler<T> AddExtraInput(string key, Action extraAction, string description) {
        _extraInputs.Add(key, new Tuple<Action, string>(extraAction, description));
        return this;
    }

    public T? ReadLine() {
        Console.WriteLine(todoText);
        _extraValidations.Values.ToList().ForEach(validationText => Console.WriteLine($"* {validationText}"));
        if (_defaultValue != null) {
            Console.WriteLine($"Default value: {_defaultValue.ToString()}");
        }

        foreach (var extraInput in _extraInputs) {
            string inputDescription = extraInput.Value.Item2;
            Console.WriteLine($"{extraInput.Key} - {inputDescription}");
        }

        while (true) {
            var userInput = Console.ReadLine() ?? string.Empty;

            foreach (var extraInput in _extraInputs) {
                if (userInput.ToUpper() == extraInput.Key) {
                    Action action = extraInput.Value.Item1;
                    action.Invoke();
                    return default;
                }
            }

            if (_defaultValue != null && string.IsNullOrEmpty(userInput)) {
                return _defaultValue;
            }

            try {
                if (inputParser == null) throw new ApplicationException("None of the extra inputs matched.");
                T parsedUserInput = inputParser.Parse(userInput);
                foreach (var extraValidation in _extraValidations) {
                    if (!extraValidation.Key.Invoke(parsedUserInput)) {
                        Console.WriteLine(extraValidation.Value);
                        throw new ApplicationException();
                    }
                }

                return parsedUserInput;
            }
            catch (Exception e) {
                Console.WriteLine("Invalid input. Try again.");
            }
        }
    }
}