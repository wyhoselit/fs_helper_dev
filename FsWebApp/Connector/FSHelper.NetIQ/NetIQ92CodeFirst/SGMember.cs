namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SGMember")]
    public partial class SGMember
    {
        public int ViewID { get; set; }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SGObjID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MemberObjID { get; set; }

        public bool IsMemberSG { get; set; }

        public int Status { get; set; }

        public int ModificationTime { get; set; }

        public virtual Object Object { get; set; }
    }
}
