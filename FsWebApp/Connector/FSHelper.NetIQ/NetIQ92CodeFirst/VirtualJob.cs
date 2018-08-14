namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VirtualJob")]
    public partial class VirtualJob
    {
        public int VirtualJobID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public int? Status { get; set; }

        public int? ObjectGroupID { get; set; }

        [StringLength(128)]
        public string CreateUser { get; set; }

        public int? CreationTime { get; set; }

        public int? VirtualJobXMLPt { get; set; }

        public int? VirtualKSID { get; set; }

        public int? MonitoringPolicyID { get; set; }

        public int? ModificationTime { get; set; }
    }
}
