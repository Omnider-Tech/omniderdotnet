using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Agents — @see omniderrest/routes/agentRoutes.js</summary>
public sealed class Agents
{
    private readonly OmniderHttpClient _http;

    public Agents(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "department_id" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
        }
        return _http.GetAsync("/agents", query, ct);
    }
}