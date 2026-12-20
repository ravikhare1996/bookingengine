using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Hosting;
using Newtonsoft.Json.Linq;

namespace ALNASA.PORTAL.UI.Models
{
    // Minimal customer-to-backend-reference ledger. No credentials or passenger documents.
    // A shared, durable directory is required when multiple portal hosts serve one owner.
    public sealed class FlightOwnershipStore
    {
        private readonly string path;
        public FlightOwnershipStore(string customer, string environment)
        {
            string directory = ConfigurationManager.AppSettings["FlightOwnershipPath"];
            if (String.IsNullOrWhiteSpace(directory))
            {
                try { directory = HostingEnvironment.MapPath("~/App_Data/FlightOwnership"); } catch { }
                if (String.IsNullOrWhiteSpace(directory)) directory = Path.Combine(AppContext.BaseDirectory, "App_Data", "FlightOwnership");
            }
            Directory.CreateDirectory(directory);
            using (var sha = SHA256.Create())
                path = Path.Combine(directory, BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(environment + "|" + customer))).Replace("-", "") + ".json");
        }

        private T Access<T>(Func<JObject, T> action, bool write)
        {
            // FileShare.None also serializes workers/processes sharing this ledger directory.
            using (var guard = new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            {
                var data = File.Exists(path) ? JObject.Parse(File.ReadAllText(path)) : new JObject { ["traces"] = new JObject() };
                T result = action(data);
                if (write)
                {
                    string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    File.WriteAllText(temporary, data.ToString(), Encoding.UTF8);
                    if (File.Exists(path)) File.Replace(temporary, path, null); else File.Move(temporary, path);
                }
                return result;
            }
        }
        private static JObject Trace(JObject data, string trace) { return data["traces"]?[trace ?? ""] as JObject; }
        public bool OwnsTrace(string trace) { return Access(d => Trace(d, trace) != null, false); }
        public void Search(string trace, JArray indices, JObject profile)
        {
            Access(d => { if (Trace(d, trace) == null) d["traces"][trace] = new JObject { ["indices"] = indices, ["profile"] = profile, ["references"] = new JArray(), ["attempts"] = new JObject() }; return true; }, true);
        }
        public bool AllowsIndex(string trace, string index)
        {
            return Access(d =>
            {
                var entry = Trace(d, trace);
                var indices = entry?["indices"] as JArray;
                if (indices == null || index == null) return false;
                if (indices.Values<string>().Contains(index)) return true;
                var profile = entry["profile"];
                bool special = (string)profile?["JourneyType"] == "5" || String.Equals((string)profile?["IsSpecialReturn"], "true", StringComparison.OrdinalIgnoreCase);
                var parts = index.Split(',');
                return special && parts.Length == 2 && parts[0] != parts[1] && parts.All(p => indices.Values<string>().Contains(p));
            }, false);
        }
        public void AddIndex(string trace, string index)
        {
            if (String.IsNullOrEmpty(index)) return;
            Access(d => { var indices = Trace(d, trace)?["indices"] as JArray; if (indices != null && !indices.Values<string>().Contains(index)) indices.Add(index); return true; }, true);
        }
        public bool BeginIntent(string trace, string key, string operation = null, int expected = 1)
        {
            return Access(d => { var entry = Trace(d, trace); if (entry == null) return false; string prior = (string)entry["bookKey"]; if (prior != null && prior != key) return false; entry["bookKey"] = key; if (operation != null) { entry["operation"] = operation; entry["expected"] = expected; } return true; }, true);
        }
        public JArray History()
        {
            return Access(d => new JArray((d["traces"] as JObject).Properties().Where(p => p.Value["bookKey"] != null).Select(p =>
            {
                string key = (string)p.Value["bookKey"];
                return new JObject { ["traceId"] = p.Name, ["clientIntentId"] = key.EndsWith(":book", StringComparison.Ordinal) ? key.Substring(0, key.Length - 5) : key,
                    ["operation"] = p.Value["operation"] ?? "BookFlight", ["expected"] = p.Value["expected"] ?? 1,
                    ["references"] = p.Value["references"].DeepClone() };
            })), false);
        }
        public JObject Profile(string trace) { return Access(d => Trace(d, trace)?["profile"]?.DeepClone() as JObject, false); }
        public bool OwnsReference(string trace, string pnr, string bookingId)
        {
            return Access(d => (Trace(d, trace)?["references"] as JArray)?.OfType<JObject>().Any(r =>
                (!String.IsNullOrEmpty(pnr) || !String.IsNullOrEmpty(bookingId)) &&
                (String.IsNullOrEmpty(pnr) || (string)r["pnr"] == pnr) &&
                (String.IsNullOrEmpty(bookingId) || (string)r["bookingId"] == bookingId)) == true, false);
        }
        public void AddReference(string trace, string pnr, string bookingId)
        {
            if (String.IsNullOrEmpty(pnr) && String.IsNullOrEmpty(bookingId)) return;
            Access(d => { var list = Trace(d, trace)?["references"] as JArray; if (list != null && !list.OfType<JObject>().Any(x => (string)x["pnr"] == pnr && (string)x["bookingId"] == bookingId)) list.Add(new JObject { ["pnr"] = pnr, ["bookingId"] = bookingId }); return true; }, true);
        }
        public void AddAttempt(string trace, string id, string state, string pnr, string bookingId)
        {
            if (String.IsNullOrEmpty(id)) return;
            Access(d => { var attempts = Trace(d, trace)?["attempts"] as JObject; if (attempts != null) attempts[id] = new JObject { ["state"] = state, ["pnr"] = pnr, ["bookingId"] = bookingId }; return true; }, true);
            AddReference(trace, pnr, bookingId);
        }
        public string AttemptTrace(string id, bool ticketed = false)
        {
            return Access(d => (d["traces"] as JObject).Properties().Where(p => p.Value["attempts"]?[id ?? ""] != null &&
                (!ticketed || String.Equals((string)p.Value["attempts"][id]["state"], "Ticketed", StringComparison.OrdinalIgnoreCase))).Select(p => p.Name).FirstOrDefault(), false);
        }
    }
}
