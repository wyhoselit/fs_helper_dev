namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TextPt")]
    public partial class TextPt
    {
        [Key]
        public int TextPointerID { get; set; }

        [Column(TypeName = "text")]
        public string TextField { get; set; }

        public int CreateTime { get; set; }

        public int ModificationTime { get; set; }

        public byte? QDW_Flag { get; set; }
    }
}
