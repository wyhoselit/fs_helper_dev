namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class KS_ObjectType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int KSID { get; set; }

        public int? TypeID { get; set; }

        public int? Status { get; set; }
    }
}
