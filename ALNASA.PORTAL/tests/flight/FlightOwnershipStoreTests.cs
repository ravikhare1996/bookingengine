using System;
using ALNASA.PORTAL.UI.Models;
using Newtonsoft.Json.Linq;
class FlightOwnershipStoreTests
{
    static int checks;
    static void Check(bool condition, string message) { checks++; if (!condition) throw new Exception(message); }
    static int Main()
    {
        string suffix = Guid.NewGuid().ToString("N");
        var a = new FlightOwnershipStore("company-a:customer-a:" + suffix, "https://flight.test/api/Flight/");
        var b = new FlightOwnershipStore("company-a:customer-b:" + suffix, "https://flight.test/api/Flight/");
        var otherCompany = new FlightOwnershipStore("company-b:customer-a:" + suffix, "https://flight.test/api/Flight/");
        a.Search("trace-owned", new JArray("index-original"), new JObject { ["AdultCount"] = 1, ["ChildCount"] = 0, ["InfantCount"] = 0 });
        Check(a.OwnsTrace("trace-owned"), "Owner lost its search");
        Check(!b.OwnsTrace("trace-owned"), "Cross-customer trace leaked");
        Check(!otherCompany.OwnsTrace("trace-owned"), "Cross-company trace leaked");
        a.AddReference("trace-owned", "PNR-A", "123");
        a.AddReference("trace-owned", "PNR-B", "456");
        Check(a.OwnsReference("trace-owned", "PNR-A", "123"), "Owner cannot access booking");
        Check(!a.OwnsReference("trace-owned", "PNR-A", "456"), "Hybrid booking reference was accepted");
        Check(!b.OwnsReference("trace-owned", "PNR-A", "123"), "Cross-customer booking leaked");
        Check(a.BeginIntent("trace-owned", "intent:book"), "First intent rejected");
        Check(a.BeginIntent("trace-owned", "intent:book"), "Stable intent rejected");
        Check(!a.BeginIntent("trace-owned", "different:book"), "Different intent replaced an uncertain booking");
        a.AddAttempt("trace-owned", "attempt-owned", "Held", "PNR-A", "123");
        Check(a.AttemptTrace("attempt-owned", true) == null, "Held attempt allowed ticket download");
        Check(b.AttemptTrace("attempt-owned") == null, "Cross-customer attempt leaked");
        a.AddAttempt("trace-owned", "attempt-owned", "Ticketed", "PNR-A", "123");
        var reloaded = new FlightOwnershipStore("company-a:customer-a:" + suffix, "https://flight.test/api/Flight/");
        Check(reloaded.AttemptTrace("attempt-owned", true) == "trace-owned", "Owned issued booking did not survive store/session reconstruction");
        a.AddIndex("trace-owned", "index-quoted");
        Check(reloaded.AllowsIndex("trace-owned", "index-quoted"), "Refreshed quote index not retained");
        Check(!b.AllowsIndex("trace-owned", "index-quoted"), "Quote ownership leaked");
        var otherEnvironment = new FlightOwnershipStore("company-a:customer-a:" + suffix, "https://other-flight.test/api/Flight/");
        Check(!otherEnvironment.OwnsTrace("trace-owned"), "Environment ownership mapping leaked");
        Check(a.History().Count == 1, "Owned history was lost");
        Check(b.History().Count == 0, "Another customer can enumerate owned history");
        Check(otherEnvironment.History().Count == 0, "Another environment can enumerate owned history");
        var ownerOne = new FlightOwnershipStore("same-customer:" + suffix, "https://flight.test/api/Flight/|owner-one");
        var ownerTwo = new FlightOwnershipStore("same-customer:" + suffix, "https://flight.test/api/Flight/|owner-two");
        ownerOne.Search("owner-trace", new JArray("index"), new JObject());
        Check(!ownerTwo.OwnsTrace("owner-trace"), "API owner namespaces leaked across credentials");
        a.Search("special-return", new JArray("OB-owned", "IB-owned"), new JObject { ["JourneyType"] = "5" });
        Check(a.AllowsIndex("special-return", "OB-owned,IB-owned"), "Owned domestic special return pair rejected");
        Check(!a.AllowsIndex("special-return", "OB-owned,foreign"), "Unowned special return component accepted");
        Check(!b.AllowsIndex("special-return", "OB-owned,IB-owned"), "Combined special return ownership leaked");
        a.Search("normal-return", new JArray("OB-owned", "IB-owned"), new JObject { ["JourneyType"] = "2" });
        Check(!a.AllowsIndex("normal-return", "OB-owned,IB-owned"), "Normal return incorrectly accepted a combined special-return index");
        Console.WriteLine("PASS: " + checks + " durable ownership/isolation assertions");
        return 0;
    }
}
