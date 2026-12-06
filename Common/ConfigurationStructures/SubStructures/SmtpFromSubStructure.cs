using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class SmtpFromSubStructure
    {
        public string Address { get; set; } = null!;
        public string Name { get; set; } = null!;



        public void Validate()
        {
            if (Address == null) throw new InvalidOperationException("Configuration value '/Smtp/From/Address' is missing or empty.");
            if (Name == null) throw new InvalidOperationException("Configuration value '/Smtp/From/Name' is missing or empty.");
        }
    }
}
