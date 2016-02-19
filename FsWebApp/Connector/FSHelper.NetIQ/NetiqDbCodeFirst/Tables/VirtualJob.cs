namespace NetiqDbCodeFirst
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

        [Required]
        [MaxLength(85)]
        public byte[] CreateUserID { get; set; }

        public int? CreationTime { get; set; }

        public int? VirtualJobXMLPt { get; set; }

        public int? VirtualKSID { get; set; }

        public int? MonitoringPolicyID { get; set; }

        public int? ModificationTime { get; set; }
    }
}
