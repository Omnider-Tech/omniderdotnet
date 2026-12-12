using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Channels — @see omniderrest/routes/channelRoutes.js</summary>
public sealed class Channels
{
    private readonly OmniderHttpClient _http;

    public Channels(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "platform" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
            if (parameters.TryGetValue("is_active", out var active) && active is not null)
            {
                query["is_active"] = active switch
                {
                    bool b => b ? "true" : "false",
                    _ => active,
                };
            }
        }
        return _http.GetAsync("/channels", query, ct);
    }

    public Task<Dictionary<string, object?>> ConnectionAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/channels/" + Uri.EscapeDataString(id) + "/connection", ct: ct);
}
