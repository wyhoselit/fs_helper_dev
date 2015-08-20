#region

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Transactions;
using EntityFramework.BulkInsert.Extensions;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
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
            : this(new StatusServerConfiguration(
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
            Logger.Debug("".TraceMethod() + "#" + dataEntries.Count);
            IStatusRepository statusRepository = new StatusRepository(StatusServerConfiguration);
            statusRepository.DataEntryDeleteDuplicate(dataEntries);

            
            var optState = new OperationStatus {Status = true};
            try
            {
                using (var context = DataContext)
                {
                    context.Database.Connection.Open();
//                    Logger.Debug("DataEntryInsert: DbConnected.");
                    using (var transactionScope = new TransactionScope())
                    {
                        // some stuff in dbcontext
                        context.BulkInsert(dataEntries);

                        context.SaveChanges();
                        transactionScope.Complete();
                        Logger.Debug("DataEntryInsert: BulkInsert. #" + dataEntries.Count);
                    }
                    //delete purge old data, DbGrooming.
                    IStatusRepository statusRepo = new StatusRepository(StatusServerConfiguration);
                    statusRepo.DatabaseGrooming();

                }
                return optState;
            }
            catch (Exception exp)
            {
                Logger.Error("Exception".TraceError(), exp);
                return OperationStatus.CreateFromException("DataEntryInsert Execption", exp);
            }
        }

        public OperationStatus DataEntryDeleteByPathTime(string path, DateTime dateTime)
        {
            Logger.Debug("".TraceMethod() + ": Path: {0} Time: {1}"
                .FormatString(
                    path,
                    dateTime)
                );
            var optState = new OperationStatus {Status = true};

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

                    
//                    http://stackoverflow.com/questions/2519866/how-do-i-delete-multiple-rows-in-entity-framework-without-foreach
                    context.DataEntries.RemoveRange(dataDelete);
//                        context.Entry(dataDelete).State = EntityState.Deleted;
                    context.SaveChanges(); 
                    Logger.Debug("".TraceMethod() + 
                        " #{0} have been deleted.".FormatString(
                         dataDelete.Count()
                         ));
                    return optState;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Delete Error.".TraceError(), exp);
                return OperationStatus.CreateFromException("DataEntryDelete: Delete Error.", exp);
            }
        }


        public List<DataEntry> GetDataEntriesByPath(string path)
        {
            Logger.Debug("".TraceMethod() + 
                ": " + path);
            using (var context = DataContext)
            {
                context.Database.Connection.Open();

                return context.DataEntries
                    .Where(p => p.ItemPath == path)
                    .ToList();
            }
        }

        public List<DataEntry> GetDataEntriesByPathTime(string path, DateTime dateTime)
        {
            Logger.Debug("".TraceMethod() +
                ": {0}: {1}".FormatString(
                path, dateTime));
            using (var context = DataContext)
            {
                context.Database.Connection.Open();

                return context.DataEntries
                    .Where(p => p.ItemPath == path
                                && Math.Abs(DbFunctions.DiffMinutes(p.TimeStamp, dateTime) ?? 10) < 1)
                    .ToList();
            }
        }

        public OperationStatus DatabaseGrooming()
        {
            var optStatus = new OperationStatus() {Status = true};
            try
            {
                if (_statusConfiguration.DbGroomingPeriod.IsNull()
                    || _statusConfiguration.DbGroomingPeriod.TotalSeconds <= 0)
                {
                    optStatus.Message = "No DbGrooming Setting.";
                    return optStatus;
                }
                    
                using (var context = DataContext)
                {
                    context.Database.Connection.Open();
//                http://stackoverflow.com/questions/25365572/how-to-compare-minutes-portion-only-of-a-timespan-in-linq-to-entities
                    var dataDelete = context.DataEntries.Where(
                        w =>
                            w.TimeStamp.HasValue &&
                            DbFunctions.DiffMinutes(w.TimeStamp.Value,DateTime.Now)
                            > _statusConfiguration.DbGroomingPeriod.TotalMinutes
                        );
                    if (!dataDelete.Any()) return optStatus;

                    optStatus.Message = dataDelete.Count() + " of data to delete.";
                    context.DataEntries.RemoveRange(dataDelete);
                    //                        context.Entry(dataDelete).State = EntityState.Deleted;
                    context.SaveChanges();
                    

                }
                return optStatus;

            }
            catch (Exception exp)
            {
                Logger.Error("".TraceMethod());
                Logger.Error("Grooming Exception", exp);
                return OperationStatus.CreateFromException("Gromming Exception", exp);
            }

            return null;
        }

        public OperationStatus DataEntryDeleteDuplicate(List<DataEntry> dataEntries)
        {
            try
            {
                Logger.Debug("".TraceMethod()+
                    ": # " + dataEntries.Count);
                var optState = new OperationStatus { Status = true };
                using (var context = DataContext)
                {
                    //https://msdn.microsoft.com/en-us/data/dn456849#open6
                    context.Database.Connection.Open();
                    //http://www.c-sharpcorner.com/UploadFile/ff2f08/delete-an-object-without-retrieving-it-in-entity-framework-6/
                    //                http://stackoverflow.com/questions/9820401/dbarithmeticexpression-arguments-must-have-a-numeric-common-type
                    foreach (var dataDelete in from timeStamp in dataEntries
                        .Select(t => t.TimeStamp)
                        .Distinct()
                                               let timedEntry = dataEntries
                                       .Where(w => w.TimeStamp == timeStamp)
                                       .ToList()
                                               let pathList = timedEntry.Select(p => p.ItemPath)
                                         .Distinct()
                                         .ToList()
                                               let dsList = timedEntry.Select(s => s.DataSourceName)
                                         .Distinct().ToList()
                                               let pfList = timedEntry.Select(s => s.ProfileName)
                              .Distinct().ToList()
                                               let stamp = timeStamp
                                               select context.DataEntries
                                                   .Where(p =>
                                                   pathList.Contains(p.ItemPath)
                                                   && dsList.Contains(p.DataSourceName)
                                                   && pfList.Contains(p.ProfileName)
                                                   && Math.Abs(DbFunctions.DiffMinutes(p.TimeStamp, stamp) ?? 10) < 1) into dataDelete
                                               where dataDelete.Any()
                                               select dataDelete)
                    {
                        Logger.Debug("".TraceMethod() +
                                     ": {0} will be deleted.".FormatString(
                            dataDelete.Count()
                            ));
                        //                    http://stackoverflow.com/questions/2519866/how-do-i-delete-multiple-rows-in-entity-framework-without-foreach
                        context.DataEntries.RemoveRange(dataDelete);
                        //                        context.Entry(dataDelete).State = EntityState.Deleted;
                        context.SaveChanges();
                    }

                    return optState;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("".TraceError() +
                             ": exception",exp);
                return OperationStatus.CreateFromException("DataEntryDeleteDuplicate: exception",exp);
            }
        }

        public static string GetSqlConnectionString()
        {
            return _statusConfiguration.DbSetting.ToSqlConnectionString();
        }
    }
}