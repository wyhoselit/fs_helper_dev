#region

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Transactions;
using EntityFramework.BulkInsert.Extensions;
using Foreshow.Helper.Model;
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

        public OperationStatus DataEntryInsert(List<DataEntry> dataEntries)
        {
            Logger.Debug("DataEntryInsert: #" + dataEntries.Count);
            foreach (var dataEntry in dataEntries)
            {
                IStatusRepository statusRepository = new StatusRepository(this.StatusServerConfiguration);
                statusRepository.DataEntryDeleteByPathTime(dataEntry.ItemPath, Convert.ToDateTime(dataEntry.TimeStamp));
            }
            var optState = new OperationStatus() {Status = true};
            try
            {
                using (var context = DataContext)
                {
                    context.Database.Connection.Open();
                    Logger.Debug("DataEntryInsert: DbConnected.");
                    using (var transactionScope = new TransactionScope())
                    {
                        // some stuff in dbcontext
                        Logger.Debug("DataEntryInsert: BulkInsert.");
                        context.BulkInsert(dataEntries);

                        context.SaveChanges();
                        transactionScope.Complete();
                    }
                }
                return optState;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("DataEntryInsert Execption", exp);
            }
        }

        public OperationStatus DataEntryDeleteByPathTime(string path, DateTime dateTime)
        {
            Logger.Debug("DataEntryDelete: Path: {0} Time: {1}"
                .FormatString(
                        path,
                        dateTime)
                );
            var optState = new OperationStatus() {Status = true};

            try
            {
                using (var context = DataContext)
                {
                    //https://msdn.microsoft.com/en-us/data/dn456849#open6
                    context.Database.Connection.Open();
                    //http://www.c-sharpcorner.com/UploadFile/ff2f08/delete-an-object-without-retrieving-it-in-entity-framework-6/
//                http://stackoverflow.com/questions/9820401/dbarithmeticexpression-arguments-must-have-a-numeric-common-type
                    var dataDelete = context.DataEntries
                                .Where(p => p.ItemPath == path
                                && Math.Abs(DbFunctions.DiffMinutes(p.TimeStamp, dateTime) ?? 10) < 1)
                                ;
                    if (!dataDelete.Any()) return optState;

                    Logger.Debug("DataEntryDelete: {0} will be deleted.".FormatString(
                        dataDelete.Count()
                        ));
//                    http://stackoverflow.com/questions/2519866/how-do-i-delete-multiple-rows-in-entity-framework-without-foreach
                    context.DataEntries.RemoveRange(dataDelete);
//                        context.Entry(dataDelete).State = EntityState.Deleted;
                    context.SaveChanges();
                  return optState;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("DataEntryDelete: Delete Error.", exp);
                return OperationStatus.CreateFromException("DataEntryDelete: Delete Error.", exp);
                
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

        public List<DataEntry> GetDataEntriesByPathTime(string path,DateTime dateTime)
        {
            Logger.Debug("GetDataEntiriesByPathTime: {0}: {1}".FormatString(
                path,dateTime));
            using (var context = DataContext)
            {
                context.Database.Connection.Open();

                return context.DataEntries
                    .Where(p => p.ItemPath == path
                    
                    && Math.Abs( DbFunctions.DiffMinutes(p.TimeStamp,dateTime) ?? 10 ) < 1)
                    .ToList();
            }
        }

        public static string GetSqlConnectionString()
        {
            return _statusConfiguration.DbSetting.ToSqlConnectionString();
        }
    }
}