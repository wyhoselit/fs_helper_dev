using System;
using System.ComponentModel.DataAnnotations;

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
                var info = "";

                info = info.Add(
                            "GroupId: {0} \n NodeId: {1}\n".FormatString(GroupId, NetworkNodeId),
                            "Group: {0}\n".FormatString(Group),
                            " ===  === ".Repeat(4),
                            "\tResourceAPIfSpeed: {0}\n".FormatString(ResourceAPIfSpeed),
                            "\tResourceAPIfStatus: {0}\n".FormatString(ResourceAPIfStatus),
                            "\tResourceAPIfType: {0}/{1}\n".FormatString(ResourceAPIfType),
                            "\tResourceSysName: {0}/{1}\n".FormatString(ResourceSysName),
                            "\tResourceAPIfName: {0}/{1}\n".FormatString(ResourceAPIfName),
                            "\tResourceLabel: {0}/{1}\n".FormatString(ResourceLabel),
                    " ===  === ".Repeat(4)
                    );
                return info;
            }
        }
    }
}