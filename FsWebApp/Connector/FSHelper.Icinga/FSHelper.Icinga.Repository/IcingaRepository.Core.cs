using System.Diagnostics;
using System.Reflection;
using Foreshow.Helper.Model;

namespace FSHelper.Icinga.Repository
{
    public partial class IcingaRepository
    {
        public OperationStatus RepoOperationStatus { get; } = new OperationStatus {Status = true};

        public virtual string AssemblyFileVersion
        {
            get { return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion; }
        }
    }
}