namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProfileOperationImplicitScope")]
    public partial class ProfileOperationImplicitScope
    {
        [Key]
        public Guid ProfileOperationId { get; set; }

        public Guid? TypeId { get; set; }

        public Guid? PropertyId { get; set; }

        public Guid? RelationshipTypeId { get; set; }

        public byte? RelationshipEndpoint { get; set; }

        public bool? IsCustomized { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagedTypeProperty ManagedTypeProperty { get; set; }

        public virtual RelationshipType RelationshipType { get; set; }
    }
}
