# Round-trip and multicity final check

TBO references: [Search rules](https://apidoc.tektravels.com/flight/Search.aspx) and [booking pathway](https://apidoc.tektravels.com/flight/Pathway.aspx).

| Journey | Expected supplier selection and flow |
| --- | --- |
| Domestic normal return | Independent outbound/inbound indexes, each quoted and booked/ticketed separately |
| Domestic special return | Two owned outbound/inbound indexes, comma separated for the combined operation |
| International normal or special return | The supplier's single combined index containing both directions |
| Multicity | The supplier's single itinerary index containing all selected segments; never fabricate it by joining independent results |

Additional corrections from this final review:

- Server and portal ownership checks now accept a domestic special-return pair only when both distinct components belong to the owned special-return search. Other journeys cannot fabricate a combined selection. Portal search ownership stores the journey metadata needed for this check.
- International special-return selections with one combined index now use the generic combined-itinerary booking flow instead of failing a domestic comma-format requirement. Special-return classification comes from the server-owned search session.
- Normal domestic return rejects identical onward/return selections.
- Both legs' fare mapping and selected SSR validation now finish before the onward mutation. Passenger lists are cloned independently, retaining each leg's supplier fares and SSR selections.
- Onward timeout, transport uncertainty or InProgress stops the return submission and returns PendingVerification with the original supplier response. Existing return failure handling preserves the onward booking under PartialSuccess (207). Automatic Book/Ticket replay remains prohibited.
- Booking normalization now requires supplier ErrorCode 0 as well as successful status and a PNR. A returned PNR with an error cannot be presented as success.

The previous read-only Test verification covered domestic and international normal return/multicity Search, FareQuote and FareRule successfully. Selected multicity SSR returned supplier ErrorCode 27 (`No SSR details found`), preserved as a business error. No actual booking or ticket issuance was performed, so these results do not certify issued tickets or supplier special-return availability.

Final verification: backend and portal builds passed; 77 backend workflow checks, 23 durable portal ownership/isolation assertions and 16 portal booking contract tests passed. The initial backend build hit disk exhaustion while copying native dependencies; redundant agent-generated build folders were removed, the existing build output reused, and the final build/tests completed successfully.

No new SQL migration or browser credential is needed for these changes. Restart the backend and reload/sign in to the portal; use a fresh search, especially for special return because the ownership ledger now saves journey metadata. Existing endpoint correction remains Test profile version 2.
