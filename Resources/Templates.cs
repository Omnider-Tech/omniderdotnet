using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Templates — @see omniderrest/routes/templateRoutes.js</summary>
public sealed class Templates
{
    private readonly OmniderHttpClient _http;

    public Templates(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "search", "message_type", "tag" })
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
        return _http.GetAsync("/templates", query, ct);
    }

    public Task<Dictionary<string, object?>> RetrieveAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/templates/" + Uri.EscapeDataString(id), ct: ct);
}