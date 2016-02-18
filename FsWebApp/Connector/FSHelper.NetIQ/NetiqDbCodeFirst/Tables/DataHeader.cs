namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataHeader")]
    public partial class DataHeader
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DataHeader()
        {
            Data = new HashSet<Datum>();
            DataLogons = new HashSet<DataLogon>();
        }

        [Key]
        public int DataID { get; set; }

        public int ParentJobID { get; set; }

        public int JobID { get; set; }

        public int Config { get; set; }

        public int nLogIter { get; set; }

        public int MCMachineObjID { get; set; }

        public int? ObjID { get; set; }

        public int KPID { get; set; }

        public int StreamID { get; set; }

        public int GraphID { get; set; }

        [Required]
        [StringLength(128)]
        public string Legend { get; set; }

        public int? DynamicLegendXMLPt { get; set; }

        public int? SchemaXMLPt { get; set; }

        public int LogLimit { get; set; }

        public short Color { get; set; }

        public short Style { get; set; }

        public double MaxVal { get; set; }

        public double MinVal { get; set; }

        public double HighWatermark { get; set; }

        public double LowWatermark { get; set; }

        public int Interval { get; set; }

        public int PtCount { get; set; }

        public int ModificationTime { get; set; }

        public int Status { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        [StringLength(256)]
        public string KPName { get; set; }

        public int? IconID { get; set; }

        [StringLength(128)]
        public string HiddenLegend { get; set; }

        [StringLength(1024)]
        public string StreamName { get; set; }

        public double? LastVal { get; set; }

        public double? StatAvgVal { get; set; }

        public double? StatMaxVal { get; set; }

        public double? StatMinVal { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar1 { get; set; }

        public byte? QDW_Flag { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Datum> Data { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DataLogon> DataLogons { get; set; }
    }
}
