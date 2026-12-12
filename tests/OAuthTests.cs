using System.Net;
using System.Text;
using Omnider;
using Omnider.Errors;
using Xunit;

namespace Omnider.Tests;

public sealed class OAuthTests
{
    private const string RfcVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";
    private const string RfcChallenge = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM";

    [Fact]
    public void CreateAuthorizationUrl_BuildsPkceS256Link()
    {
        var client = new OmniderClient("", "https://rest.example.test");
        var result = client.OAuth.CreateAuthorizationUrl(new Dictionary<string, object?>
        {
            ["client_id"] = "omnider-mcp",
            ["redirect_uri"] = "https://app.example.com/oauth/callback",
            ["scope"] = new[] { "contacts:list", "messages:send" },
            ["state"] = "demo-state",
            ["code_verifier"] = RfcVerifier,
        });

        Assert.Equal(RfcVerifier, result["code_verifier"]);
        Assert.Equal(RfcChallenge, result["code_challenge"]);
        Assert.Equal("demo-state", result["state"]);

        var uri = new Uri(result["url"]!.ToString()!);
        Assert.Equal("/oauth/authorize", uri.AbsolutePath);
        var query = ParseQuery(uri.Query);
        Assert.Equal("code", query.GetValueOrDefault("response_type"));
        Assert.Equal("omnider-mcp", query.GetValueOrDefault("client_id"));
        Assert.Equal("https://app.example.com/oauth/callback", query.GetValueOrDefault("redirect_uri"));
        Assert.Equal("contacts:list messages:send", query.GetValueOrDefault("scope"));
        Assert.Equal(RfcChallenge, query.GetValueOrDefault("code_challenge"));
        Assert.Equal("S256", query.GetValueOrDefault("code_challenge_method"));
    }

    [Fact]
    public void CreateAuthorizationUrl_RequiresClientId()
    {
        var client = new OmniderClient("", "https://rest.example.test");
        Assert.Throws<OmniderException>(() => client.OAuth.CreateAuthorizationUrl(new Dictionary<string, object?>
        {
            ["client_id"] = "",
            ["redirect_uri"] = "https://app.example.com/cb",
        }));
    }

    [Fact]
    public async Task ExchangeCode_PostsWithoutAuthHeaders()
    {
        var handler = new StubHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"access_token\":\"access-1\"}", Encoding.UTF8, "application/json"),
            });
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://rest.example.test/") };
        var client = new OmniderClient("", "https://rest.example.test", http);

        var res = await client.OAuth.ExchangeCodeAsync(new Dictionary<string, object?>
        {
            ["code"] = "auth-code",
            ["redirect_uri"] = "https://app.example.com/oauth/callback",
            ["client_id"] = "omnider-mcp",
            ["code_verifier"] = RfcVerifier,
        });

        Assert.Equal("access-1", res["access_token"]?.ToString());
        Assert.NotNull(handler.LastRequest);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/oauth/token", handler.LastRequest.RequestUri!.AbsolutePath);
        Assert.False(handler.LastRequest.Headers.Contains("Authorization"));
        Assert.False(handler.LastRequest.Headers.Contains("X-API-Token"));
    }

    [Fact]
    public void Client_AllowsEmptyApiKey()
    {
        var client = new OmniderClient("");
        Assert.Equal("", client.ApiKey);
        Assert.NotNull(client.OAuth);
    }

    private static Dictionary<string, string> ParseQuery(string queryString)
    {
        var result = new Dictionary<string, string>();
        var q = queryString.TrimStart('?');
        if (string.IsNullOrEmpty(q)) return result;
        foreach (var part in q.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var eq = part.IndexOf('=');
            if (eq < 0) continue;
            var key = Uri.UnescapeDataString(part[..eq]);
            var value = Uri.UnescapeDataString(part[(eq + 1)..]);
            result[key] = value;
        }
        return result;
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _factory;
        public HttpRequestMessage? LastRequest { get; private set; }

        public StubHandler(Func<HttpRequestMessage, HttpResponseMessage> factory) => _factory = factory;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(_factory(request));
        }
    }
}