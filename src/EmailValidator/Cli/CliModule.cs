using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmailValidator.Cli;

public sealed class CliModule
{
    private readonly IReadOnlyDictionary<string, ICliCommand> _commands;
    private readonly ILogger<CliModule> _logger;

    public CliModule(IEnumerable<ICliCommand> commands, ILogger<CliModule> logger)
    {
        _commands = commands.ToDictionary(command => command.Name, StringComparer.OrdinalIgnoreCase);
        _logger = logger;
    }

    public async Task<int> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
    {
        if (args.Length == 0)
        {
            PrintHelp();
            return 1;
        }

        var commandName = args[0];
        if (!_commands.TryGetValue(commandName, out var command))
        {
            _logger.LogError("Unknown command '{Command}'.", commandName);
            PrintHelp();
            return 1;
        }

        return await command.ExecuteAsync(args[1..], cancellationToken);
    }

    private void PrintHelp()
    {
        _logger.LogInformation("Available commands:");
        foreach (var command in _commands.Values)
        {
            _logger.LogInformation("  {Name} - {Description}", command.Name, command.Description);
        }
    }
}
