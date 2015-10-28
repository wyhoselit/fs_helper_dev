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

        public string ResourceDisplaySpeed { get; set; }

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
                    "Group: " + Group,
                    " ===  ===  ===  ===  ===  ===  ===  === ",
                    "\tResourceDisplaySpeed: " + ResourceDisplaySpeed,
                    "\tResourceAPIfStatus: " + ResourceAPIfStatus,
                    "\tResourceAPIfType: " + ResourceAPIfType,
                    "\tResourceSysName: " + ResourceSysName,
                    "\tResourceAPIfName: " + ResourceAPIfName,
                    "\tResourceLabel: " + ResourceLabel,
                    " ===  ===  ===  ===  ===  ===  ===  === "
                    );
                return info;
            }
        }
    }
}