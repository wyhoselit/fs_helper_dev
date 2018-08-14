namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AgentKey")]
    public partial class AgentKey
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MachineObjID { get; set; }

        [Column("AgentKey")]
        [Required]
        public byte[] AgentKey1 { get; set; }
    }
}
