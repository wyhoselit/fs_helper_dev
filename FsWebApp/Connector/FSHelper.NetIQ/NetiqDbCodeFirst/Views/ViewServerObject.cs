namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ViewServerObject")]
    public partial class ViewServerObject
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ViewID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SrvObjID { get; set; }

        public int? MachObjID { get; set; }

        public int IconID { get; set; }

        public int? ModificationTime { get; set; }

        public int Status { get; set; }

        public byte? QDW_Flag { get; set; }

        public virtual Object Object { get; set; }

        public virtual View View { get; set; }
    }
}
