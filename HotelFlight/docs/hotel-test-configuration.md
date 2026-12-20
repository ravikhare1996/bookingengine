# Hotel test credential selection

Local configuration selects `Tbo:Hotel:CredentialMode = Test`. Hotel Search, PreBook and booking services receive `Tbo:Credentials:TestUsername` / `TestPassword` as their effective credentials. Missing test credentials cause an error; there is no fallback to the other credential pair. Flight configuration is independent.

The mode selects credentials only. Configure the TBO-assigned URLs under `Tbo:Hotel` for the same account. An endpoint's environment cannot be inferred merely from a credential property's name.

Read-only network verification:

```powershell
dotnet run --project tests/HotelPreBook.Checks/HotelPreBook.Checks.csproj -- --test-network "FULL_BACKEND_FOLDER"
```

This command forces Test credentials and calls Search, then PreBook only if Search returns an offer. It never calls Book.

The initial affiliate endpoint check returned supplier status 401. On 21 September, the configured test pair succeeded on `https://api.tbotechnology.in/TBOHolidays_HotelAPI/Search` for all eight required occupancy patterns. Local Search/PreBook URLs now use that test API base. PreBook returned supplier 300, Insufficient Balance, for all eight cases. Book was not called; its endpoint/contract still requires confirmation for this API family. Existing live credential values were preserved and were not used as a retry. See `hotel-certification-result-2026-09-21.md` for the evidence and data-sync totals.
