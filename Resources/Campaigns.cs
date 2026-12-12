using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Campaigns — @see omniderrest/routes/campaignRoutes.js</summary>
public sealed class Campaigns
{
    private readonly OmniderHttpClient _http;

    public Campaigns(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "search", "channel_id", "status" })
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
        return _http.GetAsync("/campaigns", query, ct);
    }
}
