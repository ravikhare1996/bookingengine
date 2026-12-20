using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;

namespace ALNASA.PORTAL.UI.Infrastructure
{
    public static class PortalSettings
    {
        private static IConfiguration _configuration;
        public static void Initialize(IConfiguration configuration) => _configuration = configuration;
        public static IConfigurationSection AppSettings => _configuration.GetSection("AppSettings");

        public static IDictionary<string,string> ImportLegacy(string path)
        {
            var values = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            var document = XDocument.Load(path);
            foreach (var section in new[] { "appSettings", "connectionStrings" })
            {
                var element = document.Root.Element(section);
                if (element == null) continue;
                var source = (string)element.Attribute("configSource");
                if (!string.IsNullOrEmpty(source)) element = XDocument.Load(Path.Combine(Path.GetDirectoryName(path), source)).Root;
                var file = (string)element.Attribute("file");
                void Import(XElement parent)
                {
                    foreach (var add in parent.Elements("add"))
                    {
                        var key = (string)add.Attribute(section == "appSettings" ? "key" : "name");
                        if (key != null)
                        {
                            var val = (string)add.Attribute(section == "appSettings" ? "value" : "connectionString");
                            if (section == "connectionStrings" && !string.IsNullOrEmpty(val))
                            {
                                if (!val.Contains("TrustServerCertificate", StringComparison.OrdinalIgnoreCase))
                                {
                                    val += ";TrustServerCertificate=True";
                                }
                            }
                            values[(section == "appSettings" ? "AppSettings:" : "ConnectionStrings:") + key] = val;
                        }
                    }
                }
                Import(element);
                if (!string.IsNullOrEmpty(file))
                {
                    var extra = Path.Combine(Path.GetDirectoryName(path), file);
                    if (File.Exists(extra)) Import(XDocument.Load(extra).Root);
                }
            }
            return values;
        }
    }
}
