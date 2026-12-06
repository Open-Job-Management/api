using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class DevelopmentSubStructure
    {
        public bool AcceptSelfSignedCertificatesInPhpForApi { get; set; } = false;

        public void Validate()
        {
            // AcceptSelfSignedCertificatesInPhpForApi is optional and defaults to false, so no validation needed for it.
        }
    }
}
