using Omnider.Http;

namespace Omnider.Resources;

/// <summary>Appointments — @see omniderrest/routes/appointmentRoutes.js</summary>
public sealed class Appointments
{
    private readonly OmniderHttpClient _http;

    public Appointments(OmniderHttpClient http) => _http = http;

    public Task<Dictionary<string, object?>> AvailabilityAsync(
        IDictionary<string, object?>? parameters = null,
        CancellationToken ct = default)
    {
        var query = new Dictionary<string, object?>();
        if (parameters is not null &&
            parameters.TryGetValue("date", out var date) &&
            date is not null)
        {
            query["date"] = date;
        }
        return _http.GetAsync("/appointments/availability", query, ct);
    }

    public Task<Dictionary<string, object?>> CreateAsync(object body, CancellationToken ct = default)
        => _http.PostAsync("/appointments", body, ct);

    public Task<Dictionary<string, object?>> RetrieveAsync(string id, CancellationToken ct = default)
        => _http.GetAsync("/appointments/" + Uri.EscapeDataString(id), ct: ct);

    /// <summary>PATCH /appointments/:id — defaults to status=cancelled when body is null.</summary>
    public Task<Dictionary<string, object?>> CancelAsync(
        string id,
        object? body = null,
        CancellationToken ct = default)
    {
        body ??= new Dictionary<string, object?> { ["status"] = "cancelled" };
        return _http.PatchAsync("/appointments/" + Uri.EscapeDataString(id), body, ct);
    }
}
