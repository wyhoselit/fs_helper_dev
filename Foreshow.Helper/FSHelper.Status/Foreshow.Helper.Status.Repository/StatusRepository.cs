#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper.Repository;
using Foreshow.Helper.Repository.Model;
using Foreshow.Helper.Status.Model;
using log4net;

#endregion

namespace Foreshow.Helper.Status.Repository
{
    public class StatusRepository : RepositoryBase<StatusDbContext>, IStatusRepository
    {
        private static StatusServerConfiguration _statusConfiguration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public StatusRepository()
            :this (new StatusServerConfiguration(
                @"CalculationConfig\CalculationProfile.xml",
                ".",
                "StatusActivityLogger"))
        {
            
        }
        public StatusRepository(StatusServerConfiguration statusConfiguration)
        {
            if (statusConfiguration.IsNull())
            {
                Logger.Error("StatusRepository: configuration is null?");
                throw new ArgumentException("Configuration not defined");
            }
            _statusConfiguration = statusConfiguration;
            if (_statusConfiguration.ProfileDefinitions.IsNull())
            {
                Logger.Error("StatusRepository: ProfileDefinition not Defined");
            }
            
        }

        public StatusServerConfiguration StatusServerConfiguration
        {
            get { return _statusConfiguration; }
        }
        public DataEntry GetDataEntryById(int id)
        {
            Logger.Debug("GetDataEntry: Get Id: " + id);
            using (var context = DataContext)
            {
                //https://msdn.microsoft.com/en-us/data/dn456849#open6
                context.Database.Connection.Open();

                var dataEntry = context.DataEntries
                    .Include("QualityType")
                    .SingleOrDefault(i => i.Id == id);
                return dataEntry;
            }
        }

        public List<DataEntry> GetDataEntriesByPath(string path)
        {
            Logger.Debug("GetDataEntiriesByPath: " + path);
            using (var context = DataContext)
            {
                context.Database.Connection.Open();

                return context.DataEntries
                    .Where(p => p.ItemPath == path)
                    .ToList();
            }
        }

        public static string GetSqlConnectionString()
        {
            return _statusConfiguration.DbSetting.ToSqlConnectionString();
        }
    }
}