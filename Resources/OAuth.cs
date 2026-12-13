using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Omnider.Errors;
using Omnider.Http;

namespace Omnider.Resources;

/// <summary>OAuth 2.1 Authorization Code + PKCE (S256).</summary>
public sealed class OAuth
{
    private const string VerifierAlphabet =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~";
    private static readonly Regex VerifierPattern = new("^[A-Za-z0-9\\-._~]+$", RegexOptions.Compiled);

    private readonly OmniderHttpClient _http;

    public OAuth(OmniderHttpClient http) => _http = http;

    public Dictionary<string, object?> CreateAuthorizationUrl(IDictionary<string, object?>? parameters = null)
    {
        parameters ??= new Dictionary<string, object?>();
        var clientId = Trim(Get(parameters, "client_id"));
        var redirectUri = Trim(Get(parameters, "redirect_uri"));
        if (string.IsNullOrEmpty(clientId))
            throw new OmniderException("client_id is required.");
        if (string.IsNullOrEmpty(redirectUri))
            throw new OmniderException("redirect_uri is required.");

        var state = Trim(Get(parameters, "state"));
        if (string.IsNullOrEmpty(state))
            state = RandomUrlSafe(32);

        var verifier = Trim(Get(parameters, "code_verifier"));
        if (string.IsNullOrEmpty(verifier))
            verifier = RandomUrlSafe(64);
        AssertValidCodeVerifier(verifier);
        var challenge = CodeChallengeS256(verifier);

        var query = new Dictionary<string, string>
        {
            ["response_type"] = "code",
            ["client_id"] = clientId,
            ["redirect_uri"] = redirectUri,
            ["state"] = state,
            ["code_challenge"] = challenge,
            ["code_challenge_method"] = "S256",
        };
        if (parameters.TryGetValue("scope", out var scopeObj) && scopeObj is not null && $"{scopeObj}" != "")
            query["scope"] = NormalizeScope(scopeObj);

        var url = $"{_http.BaseUri}/oauth/authorize?{BuildQuery(query)}";
        return new Dictionary<string, object?>
        {
            ["url"] = url,
            ["state"] = state,
            ["code_verifier"] = verifier,
            ["code_challenge"] = challenge,
        };
    }

    public Task<Dictionary<string, object?>> ExchangeCodeAsync(
        IDictionary<string, object?> parameters,
        CancellationToken ct = default)
    {
        var code = Trim(Get(parameters, "code"));
        var redirectUri = Trim(Get(parameters, "redirect_uri"));
        var clientId = Trim(Get(parameters, "client_id"));
        var verifier = Get(parameters, "code_verifier")?.ToString() ?? "";
        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(redirectUri) ||
            string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(verifier))
        {
            throw new OmniderException(
                "code, redirect_uri, client_id, and code_verifier are required.");
        }

        return _http.PostPublicAsync(
            "/oauth/token",
            new Dictionary<string, object?>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = code,
                ["redirect_uri"] = redirectUri,
                ["client_id"] = clientId,
                ["code_verifier"] = verifier,
            },
            ct);
    }

    public Task<Dictionary<string, object?>> RefreshAsync(
        IDictionary<string, object?> parameters,
        CancellationToken ct = default)
    {
        var refreshToken = Trim(Get(parameters, "refresh_token"));
        var clientId = Trim(Get(parameters, "client_id"));
        if (string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(clientId))
            throw new OmniderException("refresh_token and client_id are required.");

        return _http.PostPublicAsync(
            "/oauth/token",
            new Dictionary<string, object?>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken,
                ["client_id"] = clientId,
            },
            ct);
    }

    private static string NormalizeScope(object scope) =>
        scope switch
        {
            string s => s.Trim(),
            System.Collections.IEnumerable e and not string =>
                string.Join(' ', e.Cast<object?>()
                    .Select(x => x?.ToString()?.Trim())
                    .Where(x => !string.IsNullOrEmpty(x))),
            _ => scope.ToString()?.Trim() ?? "",
        };

    private static void AssertValidCodeVerifier(string verifier)
    {
        if (verifier.Length is < 43 or > 128 || !VerifierPattern.IsMatch(verifier))
        {
            throw new OmniderException(
                "code_verifier must be 43–128 characters from [A-Za-z0-9-._~].");
        }
    }

    private static string CodeChallengeS256(string verifier)
    {
        var hash = SHA256.HashData(Encoding.ASCII.GetBytes(verifier));
        return Base64UrlEncode(hash);
    }

    private static string Base64UrlEncode(byte[] data) =>
        Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static string RandomUrlSafe(int length)
    {
        Span<byte> bytes = stackalloc byte[length];
        RandomNumberGenerator.Fill(bytes);
        var chars = new char[length];
        for (var i = 0; i < length; i++)
            chars[i] = VerifierAlphabet[bytes[i] % VerifierAlphabet.Length];
        return new string(chars);
    }

    private static string BuildQuery(Dictionary<string, string> query) =>
        string.Join("&", query.Select(kv =>
            $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}"));

    private static string Trim(object? value) =>
        value?.ToString()?.Trim() ?? "";

    private static object? Get(IDictionary<string, object?> parameters, string key) =>
        parameters.TryGetValue(key, out var value) ? value : null;
}