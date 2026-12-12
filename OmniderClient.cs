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
    public Labels Labels { get; }
    public Departments Departments { get; }
    public Agents Agents { get; }
    public Templates Templates { get; }
    public WhatsappTemplates WhatsappTemplates { get; }
    public Campaigns Campaigns { get; }
    public Channels Channels { get; }
    public Appointments Appointments { get; }
    public Calls Calls { get; }
    public Messages Messages { get; }
    public Emails Emails { get; }
    public Conversations Conversations { get; }

    public OmniderClient(string apiKey = "", string? baseUri = null, HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        ApiKey = apiKey ?? "";
        BaseUri = (baseUri ?? DefaultBaseUri).TrimEnd('/');
        var http = new OmniderHttpClient(BaseUri, ApiKey, httpClient, timeout);
        Contacts = new Contacts(http);
        OAuth = new OAuth(http);
        Labels = new Labels(http);
        Departments = new Departments(http);
        Agents = new Agents(http);
        Templates = new Templates(http);
        WhatsappTemplates = new WhatsappTemplates(http);
        Campaigns = new Campaigns(http);
        Channels = new Channels(http);
        Appointments = new Appointments(http);
        Calls = new Calls(http);
        Messages = new Messages(http);
        Emails = new Emails(http);
        Conversations = new Conversations(http);
    }
}
