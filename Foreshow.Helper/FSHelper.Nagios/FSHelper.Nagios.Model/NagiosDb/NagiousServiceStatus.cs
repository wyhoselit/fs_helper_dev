using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
    [Table("Nagios_ServiceStatus")]
    public class NagiosServiceStatus
    {
        [Key]
        [Column("servicestatus_id")]
        public int ServiceStatusId { get; set; }
        [Column("service_object_id")]
        public int ServiceObjectId { get; set; }
        [Column("status_update_time")]
        public DateTime StatusUpdateTime { get; set; }
        [Column("output")]
        public string Output { get; set; }

        [Column("long_output")]
        public string LongOutput { get; set; }


        [Column("perfdata")]
        public string Perfdata { get; set; }
        [Column("current_state")]
        public int CurrentState { get; set; }

        [Column("last_state_change")]
        public DateTime LastStateChange { get; set; }

//        public virtual NagiosServices NagiosServices { get; set; }

    }
}
