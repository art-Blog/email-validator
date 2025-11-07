using EmailValidator.Rules;

namespace EmailValidator.Cli;

public sealed class ShowRulesCommand : ICliCommand
{
    private readonly RuleDefinitionProvider _provider;

    public ShowRulesCommand(RuleDefinitionProvider provider)
    {
        _provider = provider;
    }

    public string Name => "rules";

    public string Description => "列出所有 FR 規則與對應測試案例";

    public Task<int> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
    {
        foreach (var rule in _provider.GetRules())
        {
            Console.Out.WriteLine($"{rule.Code}\t{rule.Description}\t{rule.TestId}");
        }

        return Task.FromResult(0);
    }
}
