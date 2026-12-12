using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Contacts resource — mirrors omniderrest /contacts routes.</summary>
public sealed class Contacts
{
    private readonly OmniderHttpClient _http;

    public Contacts(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "search", "channel_id", "platform" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
        }
        return _http.GetAsync("/contacts", query, ct);
    }

    public Task<Dictionary<string, object?>> FindAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "phone", "whatsapp", "email" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
        }
        return _http.GetAsync("/contacts/find", query, ct);
    }

    public Task<Dictionary<string, object?>> RetrieveAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/contacts/" + Uri.EscapeDataString(id), ct: ct);

    public Task<Dictionary<string, object?>> CreateAsync(object body, CancellationToken ct = default)
        => _http.PostAsync("/contacts", body, ct);

    public Task<Dictionary<string, object?>> CaptureAsync(object body, CancellationToken ct = default)
        => _http.PostAsync("/contacts/capture", body, ct);

    public Task<Dictionary<string, object?>> UpdateAsync(string id, object body, CancellationToken ct = default)
        => _http.PutAsync("/contacts/" + Uri.EscapeDataString(id), body, ct);

    public Task<Dictionary<string, object?>> UpsertAsync(object body, CancellationToken ct = default)
        => _http.PutAsync("/contacts/update", body, ct);
}
