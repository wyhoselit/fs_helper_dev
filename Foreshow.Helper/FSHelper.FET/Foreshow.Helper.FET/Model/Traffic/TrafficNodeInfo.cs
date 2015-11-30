// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficNodeInfo.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic node info.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;

    #endregion

    /// <summary>
    ///     The traffic node info.
    /// </summary>
    [Serializable]
    public class TrafficNodeInfo
    {
        /// <summary>
        ///     Gets or sets the network node id.
        ///     id
        /// </summary>
        [Key]
        public string NetworkNodeId { get; set; }

        /// <summary>
        ///     Gets or sets the group.
        ///     group
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        ///     Gets or sets the group id.
        /// </summary>
        public string GroupId { get; set; }

        /// <summary>
        ///     Gets or sets the resource display speed.
        ///     resource[DisplaySpeed]
        /// </summary>
        public string ResourceDisplaySpeed { get; set; }

        /// <summary>
        ///     Gets or sets the resource ap if status.
        ///     ,resource[AP_ifStatus],
        /// </summary>
        public string ResourceAPIfStatus { get; set; }

        /// <summary>
        ///     Gets or sets the resource ap if type.
        ///     resource[AP_ifType],
        /// </summary>
        public string ResourceAPIfType { get; set; }

        /// <summary>
        ///     Gets or sets the resource sys name.
        ///     resource[sysName],
        /// </summary>
        public string ResourceSysName { get; set; }

        /// <summary>
        ///     Gets or sets the resource ap if name.
        ///     resource[AP_ifName],
        /// </summary>
        public string ResourceAPIfName { get; set; }

        /// <summary>
        ///     Gets or sets the resource name.
        ///     resourceName,
        /// </summary>
        public string ResourceName { get; set; }

        /// <summary>
        ///     Gets or sets the resource label.
        ///     resourceLabel,
        /// </summary>
        public string ResourceLabel { get; set; }

        /// <summary>
        /// The type.
        /// Type
        /// </summary>
        public string NodeType { get; set; }

        /// <summary>
        ///     Gets the node info.
        /// </summary>
        public string NodeInfo
        {
            get
            {
                var info = string.Empty.Add(
                    "GroupId: {0} \n NodeId: {1}".FormatString(GroupId, NetworkNodeId), 
                    "Group: " + Group, 
                    " ===  ===  ===  ===  ===  ===  ===  === ", 
                    "\tResourceDisplaySpeed: " + ResourceDisplaySpeed, 
                    "\tResourceAPIfStatus: " + ResourceAPIfStatus, 
                    "\tResourceAPIfType: " + ResourceAPIfType, 
                    "\tResourceSysName: " + ResourceSysName, 
                    "\tResourceAPIfName: " + ResourceAPIfName, 
                    "\tResourceLabel: " + ResourceLabel, 
                    "\t Type: " + NodeType, 
                    " ===  ===  ===  ===  ===  ===  ===  === ");
                return info;
            }
        }
    }
}