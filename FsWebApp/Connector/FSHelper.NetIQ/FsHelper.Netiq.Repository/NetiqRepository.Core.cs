using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsHelper.Netiq.Repository
{
    public partial class NetiqRepository
    {
        private static readonly OperationStatus _repoOperationStatus = new OperationStatus {Status =  true};
        
        public OperationStatus RepoOperationStatus => _repoOperationStatus;
    }
}
