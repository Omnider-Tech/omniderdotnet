using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Departments — @see omniderrest/routes/departmentRoutes.js</summary>
public sealed class Departments
{
    private readonly OmniderHttpClient _http;

    public Departments(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null && parameters.TryGetValue("page", out var page) && page is not null)
            query["page"] = page;
        return _http.GetAsync("/departments", query, ct);
    }
}