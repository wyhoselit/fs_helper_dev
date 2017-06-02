using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace FSHelper.Nagios.Repository
{
    public partial class NagiosRepository
    {

        private OperationStatus _repoOperationStatus = new OperationStatus { Status = true };

        public OperationStatus RepoOperationStatus => _repoOperationStatus;


        public virtual string AssemblyFileVersion
        {
            get { return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion; }
        }


    }
}
