using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.ExtraData.Model;
using FsHelper.ExtraData.Repository;
using FsWeb.Repository.FsDashboard.ExtraData;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private ICache extraMemoryData = new InMemoryCache("ExtraDataMemory");

        public List<ExtraDataFormat> GetAllExtraData()
        {
            IExtraDataRepository repo = new ExtraDataRepository();

            _webAppRepo.GetAllExtraDataConfiguations()
                .Where(w => w.Active)
                .ToList()
                .ForEach(c => repo.AddConfig(c.Config));
            var allData = repo.GetExtraAllData();
            return allData;
        }
        
    }
}