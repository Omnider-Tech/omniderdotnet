using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Omnider.Errors;

namespace Omnider.Http;

public sealed class OmniderHttpClient
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly bool _ownsClient;

    public string BaseUri { get; }

    public OmniderHttpClient(string baseUri, string apiKey, HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        BaseUri = baseUri.TrimEnd('/');
        _apiKey = apiKey;
        _ownsClient = httpClient is null;
        _http = httpClient ?? new HttpClient { Timeout = timeout ?? TimeSpan.FromSeconds(30) };
        if (_http.BaseAddress is null)
        {
            _http.BaseAddress = new Uri(BaseUri + "/");
        }
    }

    public async Task<Dictionary<string, object?>> GetAsync(string path, IDictionary<string, object?>? query = null, CancellationToken ct = default)
        => await RequestAsync(HttpMethod.Get, path, query, null, isPublic: false, ct);

    public async Task<Dictionary<string, object?>> PostAsync(string path, object? body = null, CancellationToken ct = default)
        => await RequestAsync(HttpMethod.Post, path, null, body, isPublic: false, ct);

    public async Task<Dictionary<string, object?>> PostPublicAsync(
        string path,
        object? body = null,
        CancellationToken ct = default)
        => await RequestAsync(HttpMethod.Post, path, null, body, isPublic: true, ct);

    public async Task<Dictionary<string, object?>> PutAsync(string path, object? body = null, CancellationToken ct = default)
        => await RequestAsync(HttpMethod.Put, path, null, body, isPublic: false, ct);

    public async Task<Dictionary<string, object?>> PatchAsync(string path, object? body = null, CancellationToken ct = default)
        => await RequestAsync(HttpMethod.Patch, path, null, body, isPublic: false, ct);

    public async Task<Dictionary<string, object?>> DeleteAsync(
        string path,
        IDictionary<string, object?>? query = null,
        CancellationToken ct = default)
        => await RequestAsync(HttpMethod.Delete, path, query, null, isPublic: false, ct);

    public async Task<Dictionary<string, object?>> RequestAsync(
        HttpMethod method,
        string path,
        IDictionary<string, object?>? query,
        object? body,
        CancellationToken ct = default)
        => await RequestAsync(method, path, query, body, isPublic: false, ct);

    public async Task<Dictionary<string, object?>> RequestAsync(
        HttpMethod method,
        string path,
        IDictionary<string, object?>? query,
        object? body,
        bool isPublic,
        CancellationToken ct = default)
    {
        var uri = path.TrimStart('/');
        var qs = BuildQuery(query);
        if (!string.IsNullOrEmpty(qs))
        {
            uri += uri.Contains('?') ? "&" + qs : "?" + qs;
        }

        using var request = new HttpRequestMessage(method, uri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        if (!isPublic && !string.IsNullOrEmpty(_apiKey))
        {
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
            request.Headers.TryAddWithoutValidation("X-API-Token", _apiKey);
        }

        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, ct).ConfigureAwait(false);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new OmniderException("Omnider API request timed out", ex);
        }

        var raw = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        object? parsed = null;
        if (!string.IsNullOrEmpty(raw))
        {
            try
            {
                parsed = JsonSerializer.Deserialize<Dictionary<string, object?>>(raw);
                parsed ??= raw;
            }
            catch (JsonException)
            {
                parsed = raw;
            }
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException(MessageFromBody(parsed, (int)response.StatusCode), (int)response.StatusCode, parsed);
        }

        if (parsed is null) return new Dictionary<string, object?>();
        if (parsed is string s) return new Dictionary<string, object?> { ["raw"] = s };
        return (Dictionary<string, object?>)parsed;
    }

    private static string BuildQuery(IDictionary<string, object?>? query)
    {
        if (query is null || query.Count == 0) return "";
        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            if (value is null) continue;
            if (value is System.Collections.IEnumerable enumerable and not string)
            {
                foreach (var item in enumerable)
                {
                    if (item is null) continue;
                    parts.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(item.ToString()!)}");
                }
            }
            else
            {
                parts.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value.ToString()!)}");
            }
        }
        return string.Join("&", parts);
    }

    private static string MessageFromBody(object? body, int status)
    {
        if (body is Dictionary<string, object?> map)
        {
            if (map.TryGetValue("error", out var error) && error is JsonElement { ValueKind: JsonValueKind.String } e && e.GetString() is { Length: > 0 } es)
                return es;
            if (map.TryGetValue("message", out var message) && message is JsonElement { ValueKind: JsonValueKind.String } m && m.GetString() is { Length: > 0 } ms)
                return ms;
            if (map.TryGetValue("error", out var errObj) && errObj is string errStr && errStr.Length > 0) return errStr;
        }
        if (body is string s && s.Length > 0) return s;
        return $"Omnider API request failed with status {status}";
    }
}
