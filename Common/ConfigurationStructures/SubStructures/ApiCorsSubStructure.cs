using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class ApiCorsSubStructure
    {
        public List<string> AllowedOrigins { get; set; } = null!;
        public List<string> AllowedHosts { get; set; } = null!;



        public void Validate()
        {
            if (AllowedOrigins == null || AllowedOrigins.Count == 0)    throw new InvalidOperationException("Configuration value '/API/CORS/AllowedOrigins' is missing or empty.");
            if (AllowedHosts == null || AllowedHosts.Count == 0)        throw new InvalidOperationException("Configuration value '/API/CORS/AllowedHosts' is missing or empty.");
        }
    }
}
