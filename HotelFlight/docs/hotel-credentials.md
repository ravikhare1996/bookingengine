# Hotel credential routing

Set secrets in `WebApi/appsettings.Local.json` or environment variables.

```json
{
  "Tbo": {
    "Credentials": {
      "ClientId": "ApiIntegrationNew",
      "EndUserIp": "YOUR_PUBLIC_SERVER_IP"
    },
    "Hotel": {
      "CredentialMode": "Test",
      "StaticCredentials": {
        "UserName": "STATIC_API_USERNAME",
        "Password": "STATIC_API_PASSWORD"
      },
      "AgencyCredentials": {
        "UserName": "YOUR_AGENCY_API_USERNAME",
        "Password": "YOUR_AGENCY_API_PASSWORD"
      }
    }
  }
}
```

Country, city, hotel-code and hotel-detail requests, including master-data sync,
use `StaticCredentials`. Search, PreBook, Book, booking lookup, vouchers,
cancellation and token authentication use `AgencyCredentials`.
`ClientId` and `EndUserIp` remain shared authentication settings.

`CredentialMode` is an environment label; it never replaces agency credentials
with static credentials. For a test agency, explicitly supply that agency's API
credentials and matching supplier URLs. Static credentials never provide a
fallback for missing agency credentials. The known static API account is rejected
when configured as an agency account.

Legacy `UserName`/`Password` map to agency credentials; legacy
`TestUsername`/`TestPassword` map only to static credentials. Prefer the separate
sections above and avoid configuring both aliases and new fields together.
Hotel settings override the shared credentials section; flight settings remain
independent. Environment variable examples:
`Tbo__Hotel__AgencyCredentials__UserName`,
`Tbo__Hotel__AgencyCredentials__Password`,
`Tbo__Hotel__StaticCredentials__UserName`,
`Tbo__Hotel__StaticCredentials__Password`.

Restart the API after changing credentials because services retain their options
and authentication tokens. Run a fresh Search before retrying PreBook.

Reference: https://apidoc.tektravels.com/hotelnew/Authorization.aspx
