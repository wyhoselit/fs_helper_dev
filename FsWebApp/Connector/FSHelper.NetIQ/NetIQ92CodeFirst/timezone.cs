namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("timezone")]
    public partial class timezone
    {
        public int id { get; set; }

        public int objid { get; set; }

        public int time { get; set; }

        public int bias { get; set; }

        public int activebias { get; set; }

        public int mt { get; set; }

        public virtual Object Object { get; set; }
    }
}
