#region

using System;
using System.Collections.Generic;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class FetSocketTrapFilter
    {
        private string _splitBy = " ";

        public FetSocketTrapFilter()
        {
            Nodes = new List<string>();
            AlertGroups = new List<string>();
            AlertKeys = new List<string>();
            Trapnames = new List<string>();
            Severities = new List<string>();
        }

        public string Node { get; set; }
        public List<string> Nodes { get; set; }

        public string AlertGroup { get; set; }
        public List<string> AlertGroups { get; set; }

        public string AlertKey { get; set; }
        public List<string> AlertKeys { get; set; }

        public string Trapname { get; set; }
        public List<string> Trapnames { get; set; }

        public string Severity { get; set; }
        public List<string> Severities { get; set; }

        public DateTime? TimeStamp { get; set; }
        public string Initial { get; set; }
        public string Identifier { get; set; }

        public string Summary { get; set; }
        public DateTime? LastOccurrence { get; set; }

        public string SplitBy
        {
            get { return _splitBy; }
            set { _splitBy = value; }
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}