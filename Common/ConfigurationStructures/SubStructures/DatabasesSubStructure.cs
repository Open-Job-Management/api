using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class DatabasesSubStructure
    {
        public DatabasesMariaDbSubStructure MariaDb { get; set; } = null!;


        public void Validate()
        {
            if (MariaDb is null) throw new InvalidOperationException("Configuration section 'Databases->MariaDB' is missing.");

            MariaDb.Validate();
        }
    }
}
