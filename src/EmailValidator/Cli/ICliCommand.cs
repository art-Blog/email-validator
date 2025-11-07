namespace EmailValidator.Cli;

public interface ICliCommand
{
    string Name { get; }

    string Description { get; }

    Task<int> ExecuteAsync(string[] args, CancellationToken cancellationToken = default);
}
