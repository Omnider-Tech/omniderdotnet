using System.Net;
using System.Text;
using Omnider;
using Xunit;

namespace Omnider.Tests;

public sealed class CatalogResourcesTests
{
    private const string ListJson =
        """{"success":true,"data":[{"id":"x1","name":"A"}],"meta":{"total":1,"page":1,"limit":500,"pages":1}}""";

    [Fact]
    public async Task LabelsList_GetsLabelsWithPage()
    {
        var handler = new QueueHandler(_ => Json(HttpStatusCode.OK, ListJson));
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://rest.example.test/") };
        var client = new OmniderClient("od_test", "https://rest.example.test", http);

        await client.Labels.ListAsync(new Dictionary<string, object?> { ["page"] = 2 });

        Assert.NotNull(handler.LastRequest);
        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("/labels", handler.LastRequest.RequestUri!.AbsolutePath);
        var q = ParseQuery(handler.LastRequest.RequestUri.Query);
        Assert.Equal("2", q.GetValueOrDefault("page"));
    }

    [Fact]
    public async Task TemplatesList_SerializesIsActiveBool()
    {
        var handler = new QueueHandler(
            _ => Json(HttpStatusCode.OK, ListJson),
            _ => Json(HttpStatusCode.OK, """{"success":true,"data":{"id":"t1","title":"Hi"}}"""));
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://rest.example.test/") };
        var client = new OmniderClient("od_test", "https://rest.example.test", http);

        await client.Templates.ListAsync(new Dictionary<string, object?>
        {
            ["page"] = 1,
            ["search"] = "siparis",
            ["message_type"] = "text",
            ["is_active"] = true,
            ["tag"] = "order",
        });
        var q = ParseQuery(handler.LastRequest!.RequestUri!.Query);
        Assert.Equal("true", q.GetValueOrDefault("is_active"));
        Assert.Equal("order", q.GetValueOrDefault("tag"));

        await client.Templates.RetrieveAsync("t1");
        Assert.Equal("/templates/t1", handler.LastRequest.RequestUri.AbsolutePath);
    }

    [Fact]
    public async Task WhatsappTemplates_ListAndRetrieve()
    {
        var handler = new QueueHandler(
            _ => Json(HttpStatusCode.OK, ListJson),
            _ => Json(HttpStatusCode.OK, """{"success":true,"data":{"id":"wt1","name":"order"}}"""));
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://rest.example.test/") };
        var client = new OmniderClient("od_test", "https://rest.example.test", http);

        await client.WhatsappTemplates.ListAsync(new Dictionary<string, object?>
        {
            ["channel_id"] = "ch_wa",
            ["meta_status"] = "APPROVED",
        });
        Assert.Equal("/whatsapp-templates", handler.LastRequest!.RequestUri!.AbsolutePath);

        await client.WhatsappTemplates.RetrieveAsync("wt1");
        Assert.Equal("/whatsapp-templates/wt1", handler.LastRequest.RequestUri.AbsolutePath);
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string json) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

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

    private sealed class QueueHandler : HttpMessageHandler
    {
        private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _queue = new();
        public HttpRequestMessage? LastRequest { get; private set; }

        public QueueHandler(params Func<HttpRequestMessage, HttpResponseMessage>[] factories)
        {
            foreach (var f in factories) _queue.Enqueue(f);
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            if (_queue.Count == 0)
                throw new InvalidOperationException("No more stubbed responses");
            return Task.FromResult(_queue.Dequeue()(request));
        }
    }
}