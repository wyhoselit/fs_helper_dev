namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactDimension")]
    public partial class FactDimension
    {
        public Guid FactId { get; set; }

        public Guid FactDimensionId { get; set; }

        public Guid DimensionId { get; set; }

        public Guid ManagementPackId { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual Dimension Dimension { get; set; }

        public virtual Fact Fact { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
