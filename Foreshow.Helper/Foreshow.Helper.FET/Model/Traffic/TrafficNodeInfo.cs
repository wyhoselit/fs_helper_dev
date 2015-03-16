#region

using System;
using System.ComponentModel.DataAnnotations;

#endregion

namespace Foreshow.Helper.FET.Model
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

        public string NodeInfo
        {
            get
            {
                var info = "".Add(
                    "GroupId: {0} \n NodeId: {1}".FormatString(GroupId, NetworkNodeId),
                    "Group: {0}".FormatString(Group),
                    " ===  ===  ===  ===  ===  ===  ===  === ",
                    "\tResourceAPIfSpeed: {0}".FormatString(ResourceAPIfSpeed),
                    "\tResourceAPIfStatus: {0}".FormatString(ResourceAPIfStatus),
                    "\tResourceAPIfType: {0}/{1}".FormatString(ResourceAPIfType),
                    "\tResourceSysName: {0}/{1}".FormatString(ResourceSysName),
                    "\tResourceAPIfName: {0}/{1}".FormatString(ResourceAPIfName),
                    "\tResourceLabel: {0}/{1}".FormatString(ResourceLabel),
                    " ===  ===  ===  ===  ===  ===  ===  === "
                    );
                return info;
            }
        }
    }
}