using Omnider.Http;

namespace Omnider.Resources;

/// <summary>WhatsApp templates — @see omniderrest/routes/whatsappTemplateRoutes.js</summary>
public sealed class WhatsappTemplates
{
    private readonly OmniderHttpClient _http;

    public WhatsappTemplates(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(IDictionary<string, object?>? parameters = null, CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "channel_id", "page", "search", "language", "meta_status", "local_status" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
        }
        return _http.GetAsync("/whatsapp-templates", query, ct);
    }

    public Task<Dictionary<string, object?>> RetrieveAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/whatsapp-templates/" + Uri.EscapeDataString(id), ct: ct);
}