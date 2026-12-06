using Common.ConfigurationStructures.SubStructures;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationStructures
{
    public class RootConfigurationStructure
    {
        public DatabasesSubStructure Databases { get; set; } = null!;
        public JwtSubStructure Jwt { get; set; } = null!;
        public ApiSubStructure Api { get; set; } = null!;
        public SmtpSubStructure Smtp { get; set; } = null!;
        public StorageDirectoriesSubStructure StorageDirectories { get; set; } = null!;
        public Argon2SubStructure Argon2 { get; set; } = null!;
        public DevelopmentSubStructure Development { get; set; } = null!;

        public void Validate()
        {
            Databases.Validate();
            Jwt.Validate();
            Api.Validate();
            Smtp.Validate();
            StorageDirectories.Validate();
            Argon2.Validate();
            Development.Validate();
        }
    }
}
