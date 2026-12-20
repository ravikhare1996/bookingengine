using System;
using System.Threading;
using Microsoft.Extensions.Configuration;

namespace ALNASA.PORTAL.Common
{
    public static class PortalConfiguration
    {
        private static IConfiguration _configuration;

        public static void Initialize(IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            Volatile.Write(ref _configuration, configuration);
        }

        public static string GetConnectionString(string name)
        {
            var configuration = Volatile.Read(ref _configuration);
            var value = configuration?.GetConnectionString(name);
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Configure ConnectionStrings:{name} before using the portal database.");
            return value;
        }
    }
}
