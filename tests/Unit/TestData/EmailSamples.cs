using System.Collections.Generic;

namespace EmailValidator.UnitTests.TestData;

public static class EmailSamples
{
    public static IEnumerable<object[]> ValidEmails => new List<object[]>
    {
        new object[] {"user@example.com"},
        new object[] {"USER+tag@sub.example.com"},
        new object[] {"first.last@example-domain.org"}
    };

    public static IEnumerable<object[]> InvalidEmails => new List<object[]>
    {
        new object[] {string.Empty},
        new object[] {"   "},
        new object[] {"noatsymbol"},
        new object[] {"two@@example.com"},
        new object[] {"@example.com"},
        new object[] {"user@"},
        new object[] {"user@example"},
        new object[] {"user@example."},
        new object[] {"user@.example"},
        new object[] {"us er@example.com"},
        new object[] {"user\n@example.com"},
        new object[] {"user!@example.com"}
    };
}
