using System;
using System.Linq;
using FSHelper.Scom.Model;

namespace FSHelper.Scom.Repository
{
    public partial class ScomRepository
    {
        public ScomAlertDataViews GetAllAlertDataViewsFromDb()
        {
            try
            {
                var alertQuery = DataContext.AlertViews
                    .Where (w => w.LanguageCode == null || w.LanguageCode== "ENU" || w.LanguageCode == "CHT")
               .GroupBy(g => g.Id)
               .Select( s =>
                   s
                   .OrderBy(o => o.LanguageCode).FirstOrDefault()
               )
               ;

                //join topEntity in DataContext.BaseManagedEntities on
                //                 new { id = a.TopLevelHostEntityId.Value, isDeleted = false }
                //equals
                //                new { id = topEntity.BaseManagedEntityId, isDeleted = topEntity.IsDeleted }
                Logger.Debug($"GetAllAlertDataViewsFromDb: Query: {alertQuery}");

                var total = alertQuery.Count();
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllAlertDataViewsFromDb: Error", exp);
            }
           
            return new ScomAlertDataViews();
        }
    }
}