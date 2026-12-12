# Omnider (.NET)

Official .NET SDK for the Omnider REST API.

## Requirements

- .NET **8.0+** SDK

## Install

```bash
dotnet add package Omnider
```

## Quick start

```csharp
using Omnider;

var omnider = new OmniderClient(
    Environment.GetEnvironmentVariable("OMNIDER_API_KEY") ?? "od_..."
);
Console.WriteLine(omnider.BaseUri);
```

## Develop

```bash
dotnet build
dotnet pack
```

## Package

| Field | Value |
|-------|-------|
| NuGet | `Omnider` |
| License | MIT |

## Contacts

| Method | HTTP |
|--------|------|
| `contacts.list` / `List` / `list` | `GET /contacts` |
| `contacts.find` | `GET /contacts/find` |
| `contacts.retrieve` | `GET /contacts/:id` |
| `contacts.create` | `POST /contacts` |
| `contacts.capture` | `POST /contacts/capture` |
| `contacts.update` | `PUT /contacts/:id` |
| `contacts.upsert` | `PUT /contacts/update` |

Auth: `Authorization: Bearer` + `X-API-Token`. Responses are native maps/dicts/objects.

## OAuth (Authorization Code + PKCE)

```text
OAuth.CreateAuthorizationUrl  → GET /oauth/authorize (URL + PKCE)
OAuth.ExchangeCodeAsync       → POST /oauth/token (authorization_code)
OAuth.RefreshAsync            → POST /oauth/token (refresh_token)
```

```csharp
var bootstrap = new OmniderClient("");
var auth = bootstrap.OAuth.CreateAuthorizationUrl(new Dictionary<string, object?> {
    ["client_id"] = "my-app",
    ["redirect_uri"] = "https://app.example.com/oauth/callback",
    ["scope"] = new[] { "contacts:list" },
});
```

Empty API key is allowed for OAuth bootstrap. Token endpoints are called without auth headers.

## Catalog resources (GET)

| Method | HTTP |
|--------|------|
| `Labels.ListAsync` | `GET /labels` |
| `Departments.ListAsync` | `GET /departments` |
| `Agents.ListAsync` | `GET /agents` |
| `Templates.ListAsync` / `RetrieveAsync` | `GET /templates`, `GET /templates/:id` |
| `WhatsappTemplates.ListAsync` / `RetrieveAsync` | `GET /whatsapp-templates`, `GET /whatsapp-templates/:id` |

`campaigns.list` → `GET /campaigns` (`page`, `search`, `channel_id`, `status`, `is_active`).

`channels.list` / `connection` → `GET /channels`, `GET /channels/:id/connection`.

`appointments.availability` / `create` / `retrieve` / `cancel` → `GET /appointments/availability`, `POST /appointments`, `GET /appointments/:id`, `PATCH /appointments/:id`.

`calls.list` / `retrieve` / `dial` → `GET /calls`, `GET /calls/:id`, `POST /calls/dial`.

`messages.status` → `GET /messages/:id/status`.

`emails.list` / `find` / `messages` / `send` / `reply` / `status` → `GET /emails`, `GET /emails/find`, `GET /emails/:id/messages`, `POST /emails/send`, `POST /emails/:conversationId/reply`, `GET /emails/:id/status`.

`conversations.list` / `find` / `messages` / `send` / `assign` / `close` / `reopen` / `addLabel` / `removeLabel` → `GET /conversations`, `GET /conversations/find`, `GET /conversations/:id/messages`, `POST /conversations/send`, `PATCH /conversations/:id/assign`, `PATCH /conversations/:id/close`, `PATCH /conversations/:id/reopen`, `PUT /conversations/:id/labels/:labelId`, `DELETE /conversations/:id/labels/:labelId`.
