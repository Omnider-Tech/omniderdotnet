using Omnider.Errors;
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

    public OmniderClient(string apiKey, string? baseUri = null, HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new OmniderException("Omnider API key must not be empty.");
        }

        ApiKey = apiKey;
        BaseUri = (baseUri ?? DefaultBaseUri).TrimEnd('/');
        var http = new OmniderHttpClient(BaseUri, apiKey, httpClient, timeout);
        Contacts = new Contacts(http);
    }
}
