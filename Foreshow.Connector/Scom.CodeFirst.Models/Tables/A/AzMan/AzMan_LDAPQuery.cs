namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_LDAPQuery
    {
        public int ID { get; set; }

        public int GroupID { get; set; }

        [Column(TypeName = "ntext")]
        public string LdapQuery { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        public virtual AzMan_AzApplicationGroup AzMan_AzApplicationGroup { get; set; }
    }
}
