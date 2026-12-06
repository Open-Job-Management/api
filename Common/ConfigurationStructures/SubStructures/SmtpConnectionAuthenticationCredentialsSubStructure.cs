using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class SmtpConnectionAuthenticationCredentialsSubStructure
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;



        public void Validate()
        {
            if (Username == null) throw new InvalidOperationException("Configuration value '/Smtp/Authentication/Credentials/Username' is missing or empty.");
            if (Password == null) throw new InvalidOperationException("Configuration value '/Smtp/Authentication/Credentials/Password' is missing or empty.");
        }
    }
}
