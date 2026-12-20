# Dynamic flight e-ticket PDF

The existing authenticated `/api/ETicket/eticket?attemptId=...` endpoint generates the redesigned PDF from the verified persisted booking snapshot. No frontend endpoint or payload change is required. Original booking ownership and Ticketed-state checks remain in place; held or partially issued bookings cannot generate an issued-ticket PDF.

The reference itinerary supplied for I5GBXD informed the aqua/coral palette and flight-card hierarchy. Its Air India Express logo was extracted for the IX header. Other airlines use packaged airline assets; unknown airlines use a text fallback. ALNASA is the configurable agency wordmark. Text and layout are generated in C#, not a static PDF overlay.

Dynamic sections: PNR and supplier BookingId, full passenger name/type/DOB/gender/nationality, ticket number and issue date, validating airline, each flight's route/airports/terminals/times, next-day arrival indicator, connection duration, baggage allowances, airline PNR when supplied, booked seat/meal/baggage selections, passenger supplier fare, lead-passenger contact and page numbers. Optional absent details are omitted or marked Not provided. Raw supplier codes are retained when no human-readable add-on description exists. Baggage SSR Weight is not assumed to mean kilograms for special-equipment codes.

PublishedFare is printed exactly from the supplier passenger fare. The document does not infer a customer payment, sum YQTax twice, reuse totals from the reference PDF, or declare itself a GST invoice/boarding pass. Full PAN/passport numbers are not printed. Test-profile downloads are visibly labeled TEST BOOKING.

Agency branding is configured server-side:

```json
"FlightTicketPdf": {
  "AgencyName": "ALNASA",
  "SupportEmail": "",
  "SupportPhone": ""
}
```

Only set real agency contact details; empty values are omitted. The renderer uses embedded Arial regular/bold/italic families so typography does not depend on fonts installed on the server. The legacy font-resolver entry point now delegates to the same resolver.

Actual verified I5GBXD data is used for the delivered preview. Long names, an unbroken long email, six segments and multiple passengers are exercised in a separate layout stress preview. Rendered page images are inspected for clipping, wrapping and pagination. Diagnostic PDFs are not new supplier bookings; this change performs no Book or Ticket mutation.

Implementation: `WebApi/Services/FlightIssuedTicketPdf.cs`; branding and Test-mode context are applied by `ETicketController`. A browser re-download after restarting the updated backend uses this layout for existing verified tickets as well as new bookings.
