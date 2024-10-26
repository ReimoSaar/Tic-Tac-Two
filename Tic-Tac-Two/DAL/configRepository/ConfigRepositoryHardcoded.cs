using Domain;
using Shared;

namespace DAL.configRepository;

public class ConfigRepositoryHardcoded : IConfigRepository {
    private readonly List<GameConfiguration> _configurations = new() {
        new GameConfiguration {
            Name = "Classic tic-tac-toe",
            BoardDim = new Vector2(3, 3),
            GridDim = new Vector2(3, 3),
            MaximumPiecesForPlayer = 5
        },
        new GameConfiguration {
            Name = "Classic tic-tac-two",
            BoardDim = new Vector2(5, 5),
            GridDim = new Vector2(3, 3),
            MaximumPiecesForPlayer = 4
        }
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

    public void SaveConfiguration(GameConfiguration config) {
    }
}