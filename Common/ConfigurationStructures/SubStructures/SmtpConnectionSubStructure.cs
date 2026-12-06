using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class SmtpConnectionSubStructure
    {
        public string Host { get; set; } = null!;
        public int Port { get; set; } = 0;
        public bool UseTls { get; set; } = false;
        public SmtpConnectionAuthenticationSubStructure Authentication { get; set; } = null!;



        public void Validate()
        {
            if (Host == null) throw new InvalidOperationException("Configuration value '/Smtp/Host' is missing or empty.");
            if (Port <= 0) throw new InvalidOperationException("Configuration value '/Smtp/Port' is missing or invalid.");
            // UseTls is optional and defaults to false, so no validation needed for it.
            Authentication.Validate();
        }
    }
}
