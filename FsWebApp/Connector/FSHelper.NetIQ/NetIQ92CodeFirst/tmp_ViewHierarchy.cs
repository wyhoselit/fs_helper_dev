namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class tmp_ViewHierarchy
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ViewID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ObjID { get; set; }

        public int? ParentObjID { get; set; }

        public int? IconID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        public int? Status { get; set; }

        public int? RootMachineObjID { get; set; }

        public int? RootSrvObjID { get; set; }

        public int? TypeID { get; set; }
    }
}
