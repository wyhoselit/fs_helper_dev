#region

using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class FetSocketTrapFilter
    {
        private string _splitBy = ";";

        public FetSocketTrapFilter()
        {
            Nodes = new List<string>();
            AlertGroups = new List<string>();
            AlertKeys = new List<string>();
            TrapNames = new List<string>();
            Severities = new List<int>();
        }

        public string Node { get; set; }
        public List<string> Nodes { get; set; }

        public string AlertGroup { get; set; }
        public List<string> AlertGroups { get; set; }

        public string AlertKey { get; set; }
        public List<string> AlertKeys { get; set; }

        public string TrapName { get; set; }
        public List<string> TrapNames { get; set; }

        public string Severity { get; set; }
        public List<int> Severities { get; set; }

        public DoubleRange SeverityRange { get; set; }

        public DateRange TimeStampRange { get; set; }
        public string Initial { get; set; }
        public string Identifier { get; set; }

        public string Summary { get; set; }
        public DateRange LastOccurrenceRange { get; set; }

        public string SplitBy
        {
            get { return _splitBy; }
            set { _splitBy = value; }
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }

        public bool IsEmpty()
        {
            return
                Equals(new FetSocketTrapFilter())
                ||
                (Node.IsEmpty()
                 && AlertGroup.IsEmpty()
                 && AlertKey.IsEmpty()
                 && TrapName.IsEmpty()
                 && Severity.IsNull()
                 && SeverityRange.IsNull()
                 && TimeStampRange.IsNull()
                 && Initial.IsEmpty()
                 && Identifier.IsEmpty()
                 && Summary.IsEmpty()
                 && LastOccurrenceRange.IsNull()
                 && (Nodes.IsNull()
                     || !Nodes.Any())
                 && (AlertGroups.IsNull()
                     || !AlertGroups.Any())
                 && (AlertKeys.IsNull()
                     || !AlertKeys.Any())
                 && (TrapNames.IsNull()
                     || !TrapNames.Any())
                 && (Severities.IsNull()
                     || !Severities.Any())
                    )
                ;
        }

        
    }
}