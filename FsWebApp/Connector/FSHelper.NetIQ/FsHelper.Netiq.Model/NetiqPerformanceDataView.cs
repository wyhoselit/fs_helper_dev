namespace FsHelper.Netiq.Model
{
    #region

    using System;

    using Foreshow.Helper;

    #endregion

    public class NetiqPerformanceDataView
    {
        public int DataID { get; set; }

        public int JobID { get; set; }

        public int? JobStatus { get; set; }

        public virtual string JobStatusView { get; set; }

        public DateTime? JobLastRunTime { get; set; }

        public string RawKSName { get; set; }

        public string ModKSName { get; set; }

        public string ModLegend { get; set; }

        public string KSLegend { get; set; }

        public string Units { get; set; }

        public string MachineName { get; set; }

        public string ServerName { get; set; }

        public string ObjectName { get; set; }

        public int MachineObjID { get; set; }

        public int? ServerObjID { get; set; }

        public int? ObjID { get; set; }

        public DateTime ModificationTime { get; set; }

        public string StreamName { get; set; }

        public double? LastVal { get; set; }

        public int Interval { get; set; }

        public int PtCount { get; set; }

        public int Status { get; set; }

        public double? StatAvgVal { get; set; }

        public double? StatMaxVal { get; set; }

        public double? StatMinVal { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        public string ReservedVarchar1 { get; set; }

        public string Views { get; set; }

        public bool InMaintenanceMode { get; set; }

        public override string ToString()
        {
            return this.ToJsonNullIgnore();
        }
    }
}