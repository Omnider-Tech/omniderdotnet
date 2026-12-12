# Agent notes — omniderdotnet

## Amaç

NuGet paketi **`Omnider`**: .NET 8+ Omnider REST API client (C#).

## Bağımsızlık

- Diğer Omnider SDK’lara ProjectReference / path yok.
- Yalnızca BCL + tercih edilen HTTP stack (`HttpClient`).

## Kimlik

| | |
|--|--|
| NuGet | `Omnider` |
| TFM | `net8.0` |
| Dil | C# |
| HTTP | `HttpClient` |
| Base URI | `https://rest.omnider.com` |

## Superpowers

Orta/büyük işlerde brainstorm → plan → TDD. Küçük fix’te atlanabilir.

## Kaynak gerçek

- `omniderweb2` API reference
- `omniderrest/routes/`

## Hedef klasör yapısı

```
omniderdotnet/
  Omnider.csproj
  OmniderClient.cs
  Http/
    OmniderHttpClient.cs
  Errors/
    OmniderException.cs
    ApiException.cs
  Resources/
    Contacts.cs
    Conversations.cs
    Emails.cs
    …
  (tests project opsiyonel: Omnider.Tests/)
  README.md
  AGENTS.md
```

## Responses (v1)

- JSON → **`JsonElement` / `Dictionary<string, object?>`** (`System.Text.Json`).
- Tam POCO graph v1’de zorunlu değil; bilinen alanlar için record opsiyonel.
- Hata: `ApiException` + StatusCode + body.

```csharp
var res = await client.Contacts.ListAsync(page: 1);
```

## Resource sırası

Http/Auth/Errors → Contacts → Conversations (+ send) → Emails → kalanlar.

## Kurallar

- Async API (`*Async` + `CancellationToken`).
- `dotnet build` / test yeşil.
- Secrets commit etme.

## Commit

Kullanıcı istemeden commit/push yok.

## Integration tests

- Secrets: gitignored `.env` (see `.env.example`). Never commit tokens.
- Vars: `OMNIDER_BASE_URI`, `OMNIDER_API_TOKEN`, `OMNIDER_REFRESH_TOKEN`.
- Live tests skip when those vars are unset.
