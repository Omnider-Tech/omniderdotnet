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

    public Task<Dictionary<string, object?>> AiAsync(string id, CancellationToken ct = default)
        => _http.GetAsync(AiPath(id), ct: ct);

    public Task<Dictionary<string, object?>> UpdateAiAsync(string id, object body, CancellationToken ct = default)
        => _http.PatchAsync(AiPath(id), body, ct);

    public Task<Dictionary<string, object?>> PersonaAsync(string id, CancellationToken ct = default)
        => _http.GetAsync(PersonaPath(id), ct: ct);

    public Task<Dictionary<string, object?>> UpdatePersonaAsync(string id, object body, CancellationToken ct = default)
        => _http.PatchAsync(PersonaPath(id), body, ct);

    public Task<Dictionary<string, object?>> AutoLabelAsync(string id, CancellationToken ct = default)
        => _http.GetAsync(AutoLabelPath(id), ct: ct);

    public Task<Dictionary<string, object?>> UpdateAutoLabelAsync(string id, object body, CancellationToken ct = default)
        => _http.PatchAsync(AutoLabelPath(id), body, ct);

    public Task<Dictionary<string, object?>> SessionReminderAsync(string id, CancellationToken ct = default)
        => _http.GetAsync(SessionReminderPath(id), ct: ct);

    public Task<Dictionary<string, object?>> UpdateSessionReminderAsync(string id, object body, CancellationToken ct = default)
        => _http.PatchAsync(SessionReminderPath(id), body, ct);

    private static string AiPath(string id) => "/channels/" + Uri.EscapeDataString(id) + "/ai";

    private static string PersonaPath(string id) => AiPath(id) + "/persona";

    private static string AutoLabelPath(string id) => AiPath(id) + "/auto-label";

    private static string SessionReminderPath(string id) => AiPath(id) + "/session-reminder";
}
