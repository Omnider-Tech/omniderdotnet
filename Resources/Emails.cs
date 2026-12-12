using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Emails — @see omniderrest/routes/emailRoutes.js</summary>
public sealed class Emails
{
    private readonly OmniderHttpClient _http;

    public Emails(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> ListAsync(
        IDictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "page", "channel_id", "contact_id", "status", "search", "platform" })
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
        return _http.GetAsync("/emails", query, ct);
    }

    public Task<Dictionary<string, object?>> FindAsync(
        IDictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null)
        {
            foreach (var key in new[] { "contact_id", "email", "channel_id" })
            {
                if (parameters.TryGetValue(key, out var value) && value is not null)
                    query[key] = value;
            }
        }
        return _http.GetAsync("/emails/find", query, ct);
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
        return _http.GetAsync("/emails/" + Uri.EscapeDataString(id) + "/messages", query, ct);
    }

    public Task<Dictionary<string, object?>> SendAsync(object body, CancellationToken ct = default)
        => _http.PostAsync("/emails/send", body, ct);

    public Task<Dictionary<string, object?>> ReplyAsync(
        string conversationId,
        object body,
        CancellationToken ct = default)
        => _http.PostAsync("/emails/" + Uri.EscapeDataString(conversationId) + "/reply", body, ct);

    public Task<Dictionary<string, object?>> StatusAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/emails/" + Uri.EscapeDataString(id) + "/status", ct: ct);
}
