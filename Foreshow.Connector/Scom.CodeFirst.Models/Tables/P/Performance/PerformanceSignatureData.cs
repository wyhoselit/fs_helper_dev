namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceSignatureData")]
    public partial class PerformanceSignatureData
    {
        public long PerformanceSignatureDataId { get; set; }

        public Guid PerformanceSignatureHistoryId { get; set; }

        public int Order { get; set; }

        public double? Average { get; set; }

        public double? Deviation { get; set; }

        public virtual PerformanceSignatureHistory PerformanceSignatureHistory { get; set; }
    }
}
