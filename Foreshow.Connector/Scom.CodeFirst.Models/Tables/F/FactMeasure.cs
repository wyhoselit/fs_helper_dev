namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactMeasure")]
    public partial class FactMeasure
    {
        public Guid FactId { get; set; }

        public Guid MeasureId { get; set; }

        public Guid FactMeasureId { get; set; }

        public Guid ManagementPackId { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual Fact Fact { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
