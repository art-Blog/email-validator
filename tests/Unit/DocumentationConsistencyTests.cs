using System;
using System.Collections.Generic;
using System.IO;
using EmailValidator.Rules;
using Xunit;

namespace EmailValidator.UnitTests;

public class DocumentationConsistencyTests
{
    [Fact]
    public void Rules_match_catalog()
    {
        var provider = new RuleDefinitionProvider();
        var catalog = provider.GetRules().ToDictionary(r => r.Code);
        var documented = LoadDocumentedRules();

        Assert.Equal(catalog.Count, documented.Count);
        foreach (var (code, rule) in catalog)
        {
            Assert.True(documented.TryGetValue(code, out var docRule), $"缺少 {code} 規則");
            Assert.Equal(rule.Description, docRule.Description);
            Assert.Equal(rule.TestId, docRule.TestId);
        }
    }

    private static Dictionary<string, RuleRow> LoadDocumentedRules()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "docs", "rules-summary.md"));
        var lines = File.ReadAllLines(path);
        var data = new Dictionary<string, RuleRow>();
        foreach (var line in lines)
        {
            if (!line.StartsWith("| FR-", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var cells = line.Split('|', StringSplitOptions.TrimEntries);
            if (cells.Length < 4)
            {
                continue;
            }

            data[cells[1]] = new RuleRow(cells[2], cells[3]);
        }

        return data;
    }

    private sealed record RuleRow(string Description, string TestId);
}
