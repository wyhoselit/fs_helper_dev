namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ObjectProp")]
    public partial class ObjectProp
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ObjID { get; set; }

        [StringLength(40)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(8)]
        public string Format { get; set; }

        [StringLength(3000)]
        public string ValueStr { get; set; }

        public int? ValueInt { get; set; }

        public double? ValueFloat { get; set; }

        public int? ValueDatetime { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Status { get; set; }

        public int? ViewID { get; set; }

        public int? MachineObjID { get; set; }
    }
}
