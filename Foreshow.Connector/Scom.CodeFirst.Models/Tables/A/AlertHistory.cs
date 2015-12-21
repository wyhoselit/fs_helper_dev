namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AlertHistory")]
    public partial class AlertHistory
    {
        public Guid AlertHistoryId { get; set; }

        public Guid AlertId { get; set; }

        public byte ResolutionState { get; set; }

        [StringLength(255)]
        public string Owner { get; set; }

        [StringLength(255)]
        public string CustomField1 { get; set; }

        [StringLength(255)]
        public string CustomField2 { get; set; }

        [StringLength(255)]
        public string CustomField3 { get; set; }

        [StringLength(255)]
        public string CustomField4 { get; set; }

        [StringLength(255)]
        public string CustomField5 { get; set; }

        [StringLength(255)]
        public string CustomField6 { get; set; }

        [StringLength(255)]
        public string CustomField7 { get; set; }

        [StringLength(255)]
        public string CustomField8 { get; set; }

        [StringLength(255)]
        public string CustomField9 { get; set; }

        [StringLength(255)]
        public string CustomField10 { get; set; }

        [StringLength(2000)]
        public string Comments { get; set; }

        public DateTime TimeModified { get; set; }

        public int TimeModifiedOffset { get; set; }

        public DateTime TimeResolutionStateLastModified { get; set; }

        public int TimeResolutionStateLastModifiedOffset { get; set; }

        public DateTime TimeResolutionStateLastModifiedInDB { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public DateTime TimeAdded { get; set; }

        [StringLength(150)]
        public string TicketId { get; set; }

        public string Context { get; set; }

        public Guid? ConnectorId { get; set; }

        public virtual Alert Alert { get; set; }
    }
}
