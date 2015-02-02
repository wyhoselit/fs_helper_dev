using System;
using System.ComponentModel.DataAnnotations;

namespace Foreshow.Helper.FET.Model.Traffic
{
    [Serializable]
    public class TrafficNodeInfo
    {
        [Key]
        public string NetworkNodeId { get; set; }

        public string Group { get; set; }

        public string GroupId { get; set; }

        public double ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }
    }
}