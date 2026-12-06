using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class ApiSubStructure
    {
        public List<string> AvailableFrom { get; set; } = null!;
        public string PrimarilyAvailableAt { get; set; } = null!;
        public ApiCorsSubStructure Cors { get; set; } = null!;



        public void Validate()
        {
            if (AvailableFrom == null || AvailableFrom.Count == 0)  throw new InvalidOperationException("Configuration value '/Api/AvailableFrom' is missing or empty.");
            if (string.IsNullOrWhiteSpace(PrimarilyAvailableAt))    throw new InvalidOperationException("Configuration value '/Api/PrimarilyAvailableAt' is missing.");
            if (Cors == null)                                       throw new InvalidOperationException("Configuration section '/Api/Cors' is missing.");

            Cors.Validate();
        }
    }
}
