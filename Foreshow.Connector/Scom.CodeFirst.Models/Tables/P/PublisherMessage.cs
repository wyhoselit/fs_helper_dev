namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class PublisherMessage
    {
        [Key]
        [Column(Order = 0)]
        public Guid PublisherId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MessageId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte MessageType { get; set; }

        public Guid? MessageStringId { get; set; }
    }
}
