using System;
using System.Collections.Generic;
using System.Text;

namespace FSStatusHelper.Model
{
    public class StatusObject
    {
        public string FullPath { get; set; }
        public string MappingPath { get; set; }
        public string NodeId { get; set; }
        public string NodeDbId { get; set; }
        public bool IsHistorinzing { get; set; }
        public string Value { get; set; }
        public DateTime Datetime {get;set;}
    }
}
