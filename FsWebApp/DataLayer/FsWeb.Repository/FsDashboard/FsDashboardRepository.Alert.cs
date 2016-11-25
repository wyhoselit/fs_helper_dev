using System;
using System.Collections.Generic;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.Alert;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public FsDbAlertList GetAllFsDbAlertList
        {
            get { return AsyncHelper.RunSync(() => GetFsDbAlertAsync()); }
        }

        public List<FsAlertView> GetFsAlertViews()
        {
            var alertList = GetAllFsDbAlertList;
            return alertList.ToFsAlertViews();
        }

        public List<FsAlertView> GetFsAlertViews(FsDbAlertFilter filter)
        {
            throw new NotImplementedException();
        }

        public List<FsPerformanceView> GetFsAlertViews(List<FsDbAlertFilter> filters)
        {
            throw new NotImplementedException();
        }
    }
}