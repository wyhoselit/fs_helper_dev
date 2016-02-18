namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ArchiveDataHeader")]
    public partial class ArchiveDataHeader
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ParentJobID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Config { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int nLogIter { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MCMachineObjID { get; set; }

        public int? ObjID { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int KPID { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StreamID { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int GraphID { get; set; }

        [Key]
        [Column(Order = 9)]
        public string Legend { get; set; }

        public int? DynamicLegendXMLPt { get; set; }

        public int? SchemaXMLPt { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LogLimit { get; set; }

        [Key]
        [Column(Order = 11)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short Color { get; set; }

        [Key]
        [Column(Order = 12)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short Style { get; set; }

        [Key]
        [Column(Order = 13)]
        public double MaxVal { get; set; }

        [Key]
        [Column(Order = 14)]
        public double MinVal { get; set; }

        [Key]
        [Column(Order = 15)]
        public double HighWatermark { get; set; }

        [Key]
        [Column(Order = 16)]
        public double LowWatermark { get; set; }

        [Key]
        [Column(Order = 17)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Interval { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        [StringLength(256)]
        public string KPName { get; set; }

        [StringLength(128)]
        public string HiddenLegend { get; set; }

        [StringLength(1024)]
        public string StreamName { get; set; }

        [Key]
        [Column(Order = 18)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        public double? LastVal { get; set; }

        public double? StatAvgVal { get; set; }

        public double? StatMaxVal { get; set; }

        public double? StatMinVal { get; set; }

        public byte? QDW_Flag { get; set; }

        public int? Status { get; set; }
    }
}
