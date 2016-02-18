namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("vDataHeader")]
    public partial class vDataHeader
    {
        [Key]
        [Column(Order = 0)]
        public int DataID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        [StringLength(256)]
        public string RawKSName { get; set; }

        [StringLength(128)]
        public string ModKSName { get; set; }

        [StringLength(255)]
        public string ModLegend { get; set; }

        [StringLength(386)]
        public string KSLegend { get; set; }

        [StringLength(255)]
        public string Units { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        [StringLength(128)]
        public string ServerName { get; set; }

        [StringLength(128)]
        public string ObjectName { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MachineObjID { get; set; }

        public int? ServerObjID { get; set; }

        public int? ObjID { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }
    }
}
