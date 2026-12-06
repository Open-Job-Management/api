using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures.SubStructures
{
    public class StorageDirectoriesSubStructure
    {
        public string Lfs { get; set; } = null!;



        public void Validate()
        {
            if (Lfs == null) throw new InvalidOperationException("Configuration value '/StorageDirectories/Lfs' is missing or empty.");
        }
    }
}
