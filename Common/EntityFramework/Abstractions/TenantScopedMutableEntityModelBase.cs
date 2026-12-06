using System;
using System.Collections.Generic;
using System.Text;
using Common.EntityFramework.EntityModels;

namespace Common.EntityFramework.Abstractions
{
    public abstract class TenantScopedMutableEntityModelBase : MutableEntityModelBase
    {
        public Guid? TenantId { get; set; }





        public TenantEntityModel? Tenant { get; set; }
    }
}
