using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace FSHelper.Scom.Repository
{
    public partial  class ScomRepository
    {
        private  OperationStatus _repoOperationStatus = new OperationStatus {Status = true};


        public OperationStatus RepoOperationStatus => _repoOperationStatus;
    }
}
