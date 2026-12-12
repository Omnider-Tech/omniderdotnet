using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Calls — @see omniderrest/routes/callRoutes.js</summary>
public sealed class Calls
{
    private readonly OmniderHttpClient _http;

    public Calls(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(
        IDictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "limit", "channel_id", "direction", "status", "from", "to" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
        }
        return _http.GetAsync("/calls", query, ct);
    }

    public Task<Dictionary<string, object?>> RetrieveAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/calls/" + Uri.EscapeDataString(id), ct: ct);

    public Task<Dictionary<string, object?>> DialAsync(object body, CancellationToken ct = default)
        => _http.PostAsync("/calls/dial", body, ct);
}
