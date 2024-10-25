using Shared;

namespace DAL;

public class ConfigRepositoryHardcoded : IConfigRepository {
    
    private readonly List<GameConfiguration> _configurations = new() {
        new GameConfiguration(
            "Classic tic-tac-toe",
            new Vector2(3, 3),
            new Vector2(3, 3),
            5
        ),
        new GameConfiguration(
            "Classic tic-tac-two",
            new Vector2(5, 5),
            new Vector2(3, 3),
            4
        )
    };
    
    public List<string> GetConfigurationNames() {
        return _configurations
            .Select(config => config.Name)
            .ToList();
    }

    public GameConfiguration GetConfigurationByName(string configurationName) {
        return _configurations
            .First(config => config.Name == configurationName);
    }

    public void SaveConfiguration(GameConfiguration config) {}
}