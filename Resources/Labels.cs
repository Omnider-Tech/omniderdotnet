using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Labels — @see omniderrest/routes/labelRoutes.js</summary>
public sealed class Labels
{
    private readonly OmniderHttpClient _http;

    public Labels(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null && parameters.TryGetValue("page", out var page) && page is not null)
            query["page"] = page;
        return _http.GetAsync("/labels", query, ct);
    }
}