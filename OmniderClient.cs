using Omnider.Http;
using Omnider.Resources;

namespace Omnider;

/// <summary>Omnider REST API client.</summary>
public sealed class OmniderClient
{
    public const string DefaultBaseUri = "https://rest.omnider.com";

    public string ApiKey { get; }
    public string BaseUri { get; }
    public Contacts Contacts { get; }
    public OAuth OAuth { get; }

    public OmniderClient(string apiKey = "", string? baseUri = null, HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        ApiKey = apiKey ?? "";
        BaseUri = (baseUri ?? DefaultBaseUri).TrimEnd('/');
        var http = new OmniderHttpClient(BaseUri, ApiKey, httpClient, timeout);
        Contacts = new Contacts(http);
        OAuth = new OAuth(http);
    }
}
