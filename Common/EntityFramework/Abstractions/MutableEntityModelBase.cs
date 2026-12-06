using System;
using System.Collections.Generic;
using System.Text;
using Common.EntityFramework.EntityModels;

namespace Common.EntityFramework.Abstractions
{
    public abstract class MutableEntityModelBase : EntityModelBase
    {
        public Guid? CreatedByUserId { get; set; }
        public DateTime? LastUpdatedAtUtc { get; set; }
        public Guid? LastUpdatedByUserId { get; set; }





        public UserEntityModel? CreatedByUser { get; set; }
        public UserEntityModel? LastUpdatedByUser { get; set; }
    }
}
