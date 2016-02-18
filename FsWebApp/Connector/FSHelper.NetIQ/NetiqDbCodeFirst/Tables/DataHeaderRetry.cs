namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataHeaderRetry")]
    public partial class DataHeaderRetry
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MCMachineObjID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int KPID { get; set; }

        public int? StreamID { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int GraphID { get; set; }

        [Key]
        [Column(Order = 4)]
        public string Legend { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LogLimit { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short Color { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short Style { get; set; }

        [Key]
        [Column(Order = 8)]
        public double MaxVal { get; set; }

        [Key]
        [Column(Order = 9)]
        public double MinVal { get; set; }

        [Key]
        [Column(Order = 10)]
        public double HighWatermark { get; set; }

        [Key]
        [Column(Order = 11)]
        public double LowWatermark { get; set; }

        [Key]
        [Column(Order = 12)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Interval { get; set; }

        [Key]
        [Column(Order = 13)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        [Key]
        [Column(Order = 14)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Status { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        [StringLength(256)]
        public string KPName { get; set; }

        public int? IconID { get; set; }

        [StringLength(128)]
        public string HiddenLegend { get; set; }

        [Key]
        [Column(Order = 15)]
        [StringLength(1024)]
        public string StreamName { get; set; }

        [Key]
        [Column(Order = 16)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Config { get; set; }

        [Key]
        [Column(Order = 17)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ParentJobID { get; set; }

        public int? ObjID { get; set; }

        [Key]
        [Column(Order = 18)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int nLogIter { get; set; }

        public int? DynamicLegendXMLPt { get; set; }

        public int? SchemaXMLPt { get; set; }

        public byte? QDW_Flag { get; set; }

        public int? Retry { get; set; }
    }
}
