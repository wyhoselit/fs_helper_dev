#region

using System;
using System.ComponentModel.DataAnnotations;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class FetSocketTrap
    {
        [Key]
        public string Node { get; set; }

        public string AlertGroup { get; set; }
        public string AlertKey { get; set; }
        public string TrapName { get; set; }
        public int Severity { get; set; }

        public DateTime TimeStamp { get; set; }
        public string Initial { get; set; }
        public string Identifier { get; set; }

        public string Summary { get; set; }
        public DateTime? LastOccurrence { get; set; }

        public virtual string Information()
        {
            return String.Empty
                .Add("Node: " + Node,
                    "Alert Group: " + AlertGroup,
                    "Alert Key: " + AlertKey,
                    "TrapName: " + TrapName,
                    "Severity: " + Severity,
                    "Time Stamp/Last Occurence: {0}/{1}".FormatString(
                        TimeStamp.ToString("yyyy-M-d HH:mm:ss")
                        , LastOccurrence.Value.ToString("yyyy-M-d HH:mm:ss")
                        ),
                    "Initial: " + Initial,
                    "Identifier: " + Identifier,
                    "Summary: " + Summary);
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}