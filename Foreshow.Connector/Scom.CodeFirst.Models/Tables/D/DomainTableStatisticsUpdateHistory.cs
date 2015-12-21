namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DomainTableStatisticsUpdateHistory")]
    public partial class DomainTableStatisticsUpdateHistory
    {
        [Key]
        public int DomainTableStatisticsUpdateHistoryRowId { get; set; }

        public int DomainTableRowId { get; set; }

        [Required]
        [StringLength(128)]
        public string StatisticName { get; set; }

        public DateTime UpdateStartDateTime { get; set; }

        public int UpdateDurationSeconds { get; set; }

        public int? RowsSampledPercentage { get; set; }
    }
}
