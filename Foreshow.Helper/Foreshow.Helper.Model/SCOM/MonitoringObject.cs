using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Foreshow.Helper.Model.SCOM
{
    public class MonitoringObject
    {

        //Microsoft.EnterpriseManagement.Core.dll
        //http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid_members.aspx

        [Key]
        public Guid Id { get; set; } //MonitoringBaseWithId.Id
        //http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid.id.aspx
        //BaseManagedEntityId

        public string DisplayName { get; set; }
        public string FullName { get; set; }

        public string Name { get; set; }
        public string Path { get; set; }

    }
}
