using Common.EntityFramework.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.EntityFramework.EntityModels
{
    public class UserEntityModel : TenantScopedMutableEntityModelBase
    {
        public required string EmailAddress { get; set; }
        public required string PasswordHash { get; set; }
        public required string FullName { get; set; }
    }
}
