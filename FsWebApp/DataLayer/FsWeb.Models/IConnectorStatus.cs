using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models
{
    public interface IConnectorStatus
    {
        DateTime LastUpdateTime { get; set; }
        int NumberOfStatus { get; set; }
        int NumberOfPerformance { get; set; }
        int NumberOfRetry { get; set; }
        bool CanConnect { get; set; }
     }
}
