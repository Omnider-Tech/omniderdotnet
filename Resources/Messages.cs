using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Messages — @see omniderrest/routes/messageRoutes.js</summary>
public sealed class Messages
{
    private readonly OmniderHttpClient _http;

    public Messages(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> StatusAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/messages/" + Uri.EscapeDataString(id) + "/status", ct: ct);
}
