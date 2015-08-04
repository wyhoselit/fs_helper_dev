using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Status.Model;

namespace Foreshow.Helper.Status.Repository
{
    public class StatusRepository : RepositoryBase<StatusDbContext>, IStatusRepository
    {

        public DataEntry GetDataEntry(int id)
        {
            using (var context = DataContext)
            {
                return context.DataEntries
                    .Include("QualityType")
                    .Where(i => i.Id == id).SingleOrDefault();

            }
        }
    }
}
