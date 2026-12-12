using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Conversations — @see omniderrest/routes/conversationRoutes.js</summary>
public sealed class Conversations
{
    private readonly OmniderHttpClient _http;

    public Conversations(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(
        IDictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "channel_id", "contact_id", "platform", "status", "search" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
            if (parameters.TryGetValue("unread", out var unread) && unread is not null)
            {
                query["unread"] = unread switch
                {
                    bool b => b ? "true" : "false",
                    _ => unread,
                };
            }
        }
        return _http.GetAsync("/conversations", query, ct);
    }

    public Task<Dictionary<string, object?>> FindAsync(
        IDictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "contact_id", "phone", "channel_id" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
        }
        return _http.GetAsync("/conversations/find", query, ct);
    }

    public Task<Dictionary<string, object?>> MessagesAsync(
        string id,
        IDictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null &&
            parameters.TryGetValue("page", out var page) &&
            page is not null)
        {
            query["page"] = page;
        }
        return _http.GetAsync("/conversations/" + Uri.EscapeDataString(id) + "/messages", query, ct);
    }

    public Task<Dictionary<string, object?>> SendAsync(object body, CancellationToken ct = default)
        => _http.PostAsync("/conversations/send", body, ct);

    public Task<Dictionary<string, object?>> AssignAsync(string id, object body, CancellationToken ct = default)
        => _http.PatchAsync("/conversations/" + Uri.EscapeDataString(id) + "/assign", body, ct);

    public Task<Dictionary<string, object?>> CloseAsync(string id, CancellationToken ct = default)
        => _http.PatchAsync("/conversations/" + Uri.EscapeDataString(id) + "/close", null, ct);

    public Task<Dictionary<string, object?>> ReopenAsync(string id, CancellationToken ct = default)
        => _http.PatchAsync("/conversations/" + Uri.EscapeDataString(id) + "/reopen", null, ct);

    public Task<Dictionary<string, object?>> AddLabelAsync(string id, string labelId, CancellationToken ct = default)
        => _http.PutAsync(
            "/conversations/" + Uri.EscapeDataString(id) + "/labels/" + Uri.EscapeDataString(labelId),
            null,
            ct);

    public Task<Dictionary<string, object?>> RemoveLabelAsync(string id, string labelId, CancellationToken ct = default)
        => _http.DeleteAsync(
            "/conversations/" + Uri.EscapeDataString(id) + "/labels/" + Uri.EscapeDataString(labelId),
            ct: ct);
}
