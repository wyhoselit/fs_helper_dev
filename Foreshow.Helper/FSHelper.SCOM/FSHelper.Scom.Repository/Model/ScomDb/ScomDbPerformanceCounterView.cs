using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Model
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PerformanceCounterView")]
    public class ScomDbPerformanceCounterView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PerformanceSourceInternalId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagedEntityId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid RuleId { get; set; }

        [StringLength(255)]
        public string InstanceName { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(225)]
        public string ObjectName { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(225)]
        public string CounterName { get; set; }

        public double? LastSampledValue { get; set; }

        [Key]
        [Column(Order = 6)]
        public double ScaleFactor { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(10)]
        public string ScaleLegend { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime LastModified { get; set; }
    }
}
