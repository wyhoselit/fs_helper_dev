namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_Group_SIDMember
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int GroupID { get; set; }

        [Key]
        [Column(Order = 1)]
        [MaxLength(85)]
        public byte[] MemberSID { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool Member { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        public virtual AzMan_AzApplicationGroup AzMan_AzApplicationGroup { get; set; }
    }
}
