using Common.EntityFramework.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.EntityFramework.EntityModels
{
    public class AddressEntityModel : TenantScopedMutableEntityModelBase
    {
        public required string? Description { get; set; }



        public required string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public required string? City { get; set; }
        public required string? County { get; set; }
        public required string? Postcode { get; set; }
        public required string? Country { get; set; }




        public required Guid? PrimaryContactUserId { get; set; }
        public UserEntityModel? PrimaryContactUser { get; set; }
    }
}
