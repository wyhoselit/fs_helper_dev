// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficGroupIDListView.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic group id list view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.FET.Helpers;
    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The traffic group id list view.
    /// </summary>
    public class TrafficGroupIdListView
    {
        // http://www.codearsenal.net/2012/12/csharp-object-to-object-mapping-automapper.html#.VO6PUVS3uko

        /// <summary>
        /// Gets or sets the group id.
        /// </summary>
        public string GroupId { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the traffic node list.
        /// </summary>
        public List<string> TrafficNodeList { get; set; }

        /// <summary>
        /// Gets the information.
        /// </summary>
        public string Information
        {
            get
            {
                try
                {
                    var info = string.Empty;
                    info = info.Add("Group Id: {0}\n".FormatString(GroupId), "# of Nodes: {0}\n".FormatString(Count));

                    var nodeLabels = TrafficNodeLabel();

                    return nodeLabels.Take(5)
                        .Aggregate(
                            info, 
                            (current, label) =>
                            current.Add(
                                "\t Node Label: {0}({1})\n \tSample 10 Member:{2}\n".FormatString(
                                    label.Label, 
                                    label.Count, 
                                    string.Join(", ", label.Members.Take(10)))));
                }
                catch (Exception exp)
                {
                    return "Exception: ".Add(exp.Message);
                }
            }
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return Information;
        }

        /// <summary>
        /// The traffic node label.
        /// </summary>
        /// <param name="splitNumber">
        /// The split number.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<LabeledString> TrafficNodeLabel(int splitNumber = 50)
        {
            // return TrafficNodeList.LabelByLeftPercent(leftPercent);
            return TrafficNodeList.LabelTrafficNodeSplit(splitNumber);
        }
    }
}