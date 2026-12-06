using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class SmtpConnectionAuthenticationSubStructure
    {
        public bool UseAuthentication { get; set; } = false;
        public SmtpConnectionAuthenticationCredentialsSubStructure Credentials { get; set; } = null!;



        public void Validate()
        {
            // UseAuthentication is optional and defaults to false, so no validation needed for it.
            Credentials.Validate();
        }
    }
}
