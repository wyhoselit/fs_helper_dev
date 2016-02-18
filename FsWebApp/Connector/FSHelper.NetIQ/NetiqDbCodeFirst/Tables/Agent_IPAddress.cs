namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Agent_IPAddress
    {
        public int? Agent_Id { get; set; }

        [Key]
        [StringLength(50)]
        public string Agent_IP { get; set; }
    }
}
