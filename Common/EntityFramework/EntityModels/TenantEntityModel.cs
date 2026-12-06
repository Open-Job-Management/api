using Common.EntityFramework.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.EntityFramework.EntityModels
{
    public class TenantEntityModel : MutableEntityModelBase
    {
        public required string Name { get; set; }
    }
}
