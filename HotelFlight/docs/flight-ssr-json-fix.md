# SSR identity lost during passenger fare mapping

The failed request's redacted workflow log contained valid Baggage, MealDynamic and SeatDynamic objects with supplier codes and prices. The frontend payload was not missing baggage identity.

ASP.NET binds object-valued passenger SSR fields as System.Text.Json.JsonElement. GetUpdatedPaxList cloned the passengers with Newtonsoft's default serializer. That serializer writes JsonElement's CLR metadata instead of the original JSON, so baggage identity disappeared before PrepareSsrAsync checked it. The resulting `Baggage selection has no supplier identity` rejection occurred before a booking mutation.

FlightSupplierJson now writes JsonElement using its original JSON contents, including null and undefined handling. Passenger fare cloning and request snapshots use that serializer. Existing Newtonsoft JArray/JObject values retain their normal representation. Supplier SSR price and identity verification remain in place.

Regression coverage recreates ASP.NET's JsonElement binding, maps passenger fares, compares baggage/meal/seat objects before and after the clone, checks request snapshots for intact codes, and inspects a mocked outbound Ticket payload for preserved codes and prices. These checks do not issue a ticket.

Validation completed: backend build passed and all 83 workflow checks passed, including the new SSR regression cases.

Frontend payload and database schema changes are not required. Restart the backend and make a fresh search before retrying checkout.
