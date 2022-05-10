using System.Collections.Generic;
using System.Linq;

namespace FsWebMonitor.Model
{
    public class ApdexAnalysis
    {
        //https://www.apdex.org/
        //https://sarkershantonu.github.io/2016/01/13/navigation-timing-user-experience/
        //There was a movement regarding Application Performance Index for applications among companies.This values refers to user satisfaction based on usages of the application.In short, Apdex refers to a value from 0 - 1 where higher value means full satisfaction.Simple formula

        //    Apdex = (Satisfied Count + Tolerating Count / 2) / Total Samples
        public int Sample { get; set; }
        public double SlaInms { get; set; }
        public double TooLow { get; set; }
        public string Url { get; set; }
        public object Setting { get; set; }
        public double Apdex => Sample > 0 ? (double) (SatisfiedCount + ToleratingCount / 2) / Sample : 0;

        public int SatisfiedCount { get; set; } = 0; // <=SlaInms
        public int ToleratingCount { get; set; } = 0; // > SlaInms
        public int FrustratedCount { get; set; } = 0; // > SlaInms*4  

        public double Max
        {
            get { return NavigationTimeAnalyses.Max(s => s.PageLoadTime); }
        }

        public double Min
        {
            get { return NavigationTimeAnalyses.Min(s => s.PageLoadTime); }
        }

        public double Average
        {
            get { return NavigationTimeAnalyses.Average(s => s.PageLoadTime); }
        }

        public List<NavigationTimeAnalysis> NavigationTimeAnalyses { get; set; } = new List<NavigationTimeAnalysis>();
    }
}