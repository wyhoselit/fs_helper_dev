using System;
using System.Collections.Generic;
using System.Linq;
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

        public string Information
        {
            get
            {
                try
                {
                    string info = String.Empty;
                    info = info.Add(
                        "Group Id: {0}\n".FormatString(GroupId),
                        "# of Nodes: {0}\n".FormatString(Count)
                        );

                    List<LabeledString> nodeLabels = TrafficNodeLabel();

                    return nodeLabels.Take(5)
                        .Aggregate(info, (current, label) 
                                    => current
                                    .Add("\t Node Label: {0}({1})\n \tSample 10 Member:{2}\n"
                                    .FormatString(label.Label, 
                                    label.Count, 
                                    string.Join(", ", label.Members.Take(10)))
                                    )
                                    );
                }
                catch (Exception exp)
                {
                    return "Exception: ".Add(
                        exp.Message
                        );
                }
            }
        }

        public override string ToString()
        {
            return Information;
        }

        public List<LabeledString> TrafficNodeLabel(int splitNumber = 50)
        {
            //return TrafficNodeList.LabelByLeftPercent(leftPercent);
            return TrafficNodeList.LabelTrafficNodeSplit(splitNumber);
        }
    }
}