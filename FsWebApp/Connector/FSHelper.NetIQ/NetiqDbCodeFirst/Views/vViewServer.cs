namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("vViewServer")]
    public partial class vViewServer
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ViewID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ServerObjID { get; set; }

        public int? MachineObjID { get; set; }

        public int? ParentObjID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string ObjectName { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TypeID { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        [StringLength(128)]
        public string ParentObjectName { get; set; }
    }
}
