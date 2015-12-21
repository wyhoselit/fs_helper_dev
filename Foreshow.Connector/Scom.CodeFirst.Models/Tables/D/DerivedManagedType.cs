namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DerivedManagedType
    {
        [Key]
        public int DerivedManagedTypeClusterKey { get; set; }

        public Guid BaseTypeId { get; set; }

        public bool BaseIsAbstract { get; set; }

        public Guid DerivedTypeId { get; set; }

        public bool DerivedIsAbstract { get; set; }

        public Guid? NonAbstractBaseTypeId { get; set; }

        public int Level { get; set; }
    }
}
