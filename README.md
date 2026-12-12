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
