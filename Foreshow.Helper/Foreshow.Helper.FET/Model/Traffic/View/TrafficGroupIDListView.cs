using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model
{
    public class TrafficGroupIdListView
    {
        //http://www.codearsenal.net/2012/12/csharp-object-to-object-mapping-automapper.html#.VO6PUVS3uko

        public string GroupId { get; set; }

        public int Count { get; set; }

        public List<string> TrafficNodeList { get; set; }

        public List<LabeledString> TrafficNodeLabel(int splitNumber = 50)
        {
            //return TrafficNodeList.LabelByLeftPercent(leftPercent);
            return TrafficNodeList.LabelTrafficNodeSplit(splitNumber);
        }

        public string Information
        {
            get
            {
                string info = String.Empty;
                info = info.Add(
                    "Group Id: {0}\n".FormatString(GroupId),
                    "# of Nodes: {0}\n".FormatString(Count)
                    );

                var nodeLabels = TrafficNodeLabel();
                foreach (var label in nodeLabels.Take(5))
                {
                    info = info.Add("\t Node Label: {0}({1})\n \tSample 10 Member:{2}\n".FormatString(
                        label.Label, label.Count,
                        string.Join(", ", label.Members.Take(10))
                        ));
                }

                return info;
            }
        }
    }

}