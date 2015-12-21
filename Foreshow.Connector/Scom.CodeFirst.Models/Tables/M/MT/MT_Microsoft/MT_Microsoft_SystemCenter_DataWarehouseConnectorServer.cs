namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$DataWarehouseConnectorServer")]
    public partial class MT_Microsoft_SystemCenter_DataWarehouseConnectorServer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
