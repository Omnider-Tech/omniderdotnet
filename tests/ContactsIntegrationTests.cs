using Xunit;

namespace Omnider.Tests;

public class ContactsIntegrationTests
{
    static ContactsIntegrationTests()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env"));
        if (!File.Exists(path))
        {
            return;
        }

        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#') || !line.Contains('='))
            {
                continue;
            }

            var i = line.IndexOf('=');
            var key = line[..i].Trim();
            var value = line[(i + 1)..].Trim().Trim('\'', '"');
            if (!string.IsNullOrEmpty(key) && Environment.GetEnvironmentVariable(key) is null)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }

    [Fact]
    public async Task ListContacts_AgainstLiveApi()
    {
        var token = Environment.GetEnvironmentVariable("OMNIDER_API_TOKEN") ?? "";
        var baseUri = Environment.GetEnvironmentVariable("OMNIDER_BASE_URI") ?? "";
        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(baseUri))
        {
            return; // skipped when secrets missing (CI without .env)
        }

        var client = new OmniderClient(token, baseUri);
        var response = await client.Contacts.ListAsync(new Dictionary<string, object?> { ["page"] = 1 });
        Assert.True(response.TryGetValue("success", out var success) && success is true);
        Assert.True(response.TryGetValue("data", out var data) && data is System.Collections.IEnumerable);
    }
}
