using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;
using log4net.Util;

namespace Foreshow.Helper.FET
{
    public class TrafficRepository : ITrafficRepository
    {
        //http://stackoverflow.com/questions/19849847/use-task-waitall-to-handle-awaited-tasks
        //private List<Task> TaskList = new List<Task>(); 

        public delegate TrafficNodes UpdateTrafficToCall();
        #region UpdateTrafficLog

        //public async Task BackgroundUpdateTrafficLog()
        //{
        //    _trafficEngine.UpdateTrafficFromRaw();
        //}

        public void UpdateTrafficLogsAsync()
        {
            //http://channel9.msdn.com/Events/TechEd/Europe/2013/DEV-B318#fbid=
            //http://www.infoq.com/articles/Async-API-Design
            //http://stackoverflow.com/questions/14870478/write-a-well-designed-async-non-async-api
            
               var tasks = new List<Task>();
                //try
                //{
                    var allTrafficLog = new List<TrafficNodes>();
                    IFileHelper fileHelper = new FileHelper();
                    List<string> currentLogs = fileHelper.GetAllFiles(_configuration.LogFolder,
                        _configuration.LogFileFilter);

                    if (currentLogs.Count == 0)
                    {
                        Logger.Debug("UpdateTrafficFromRaw: No New log File in Folder [{0}] to update.".FormatString(
                            _configuration.LogFolder
                            ));
                    }
                    //Lock File
                    var lockFiles = new List<string>();

                    foreach (string currentLog in currentLogs)
                    {
                        Logger.Debug("UpdateTrafficFromRaw: currentLog {0} File will be lock.".FormatString(currentLog));

                        string lockFile = currentLog + ".lock";
                        OperationStatus mvStatus = fileHelper.MoveFile(currentLog, lockFile, 10);
                        if (mvStatus.Status)
                        {
                            lockFiles.Add(lockFile);
                        }
                        else
                        {
                            Logger.Warn("UpdateTrafficFromRaw: Cannot Lock {0} File.".FormatString(currentLog));
                        }
                    }
                    if (lockFiles.Any())
                    {
                        tasks.Add(UpdateTrafficFromRawAsync(lockFiles));
                    }
                    Task.WhenAll(tasks);
                //}
                //catch (Exception exp)
                //{
                //    Logger.Error("UpdateTrafficFromRaw: Exception Error", exp);
                //}
            


        }
        public async Task UpdateTrafficFromRawAsync(List<string> lockFiles )
        {
            
            try
            {
                var allTrafficLog = new List<TrafficNodes>();
               
                foreach (string lockFile in lockFiles)
                {
                    Logger.Debug("UpdateTrafficFromRaw: Try to parse {0}".FormatString(lockFile));

                    //TrafficNodes nodesData = ParseTrafficLog(lockFile);
                    var nodesData = await _trafficEngine.ParseTrafficLogAsync(lockFile);

                    if (nodesData.Count > 0)
                    {
                        allTrafficLog.Add(nodesData);
                    }
                }
                var allGroupedNode = allTrafficLog.ToGroupByNodeId();

                if (allGroupedNode.Any())
                {
                    //save it not cache
                    _trafficEngine.SaveCacheFile(allGroupedNode.ToTrafficNoteHistory());
                }
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateTrafficFromRaw: Exception Error", exp);
            }

            //return allTrafficLog;
        }


        public void UpdateTrafficLog(bool async = true)
        {
            
            Logger.Debug("UpdateTrafficLog: Call Update Traffic Log with {0}".FormatString(async ? "Async" : "normal"));
            // http://stackoverflow.com/questions/5290690/creating-a-new-background-thread-each-time-i-invoke-specific-method
            UpdateTrafficToCall updateTraffic = () =>
            {
                
                var opStatus = new OperationStatus {Status = true};
                opStatus.Stopwatch.Start();
                TrafficNodes allGroupedNode = new TrafficNodes();
                Logger.Debug("UpdateTrafficLog: Call update Traffic From raw");
                List<TrafficNodes> allTrafficData = _trafficEngine.UpdateTrafficFromRaw();
                opStatus.Stopwatch.Stop();

                if (allTrafficData.Count > 0)
                {
                    Logger.Info("UpdateTrafficLog: span: {0}".FormatString(
                        opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                        ));
                    allGroupedNode = allTrafficData.ToGroupByNodeId();
                    //UPDATE CURRENT NODES
                    //_trafficNodes = allGroupedNode;
                    //SAVE TO CACHE.
                    Logger.Debug("UpdateTrafficLog: Call Save Cache File");
                    _trafficEngine.SaveCacheFile(allGroupedNode.ToTrafficNoteHistory());

                }

                return allGroupedNode;
            };
            if (async)
            {

                // TODO async have Tread A Thread­Abor­tEx­cep­tion is thrown in a thread pool thread, because Abort was called.
                //TaskList.Add(BackgroundUpdateTrafficLog());
                    
                //http://stackoverflow.com/questions/2528907/spawn-multiple-threads-for-work-then-wait-until-all-finished
                //Task<int>[] tasks = new Task<int>[1];
                //tasks[0] = Task<int>.Factory.StartNew(updateTraffic, null);
                
                //Task.WaitAll(Task.Factory.StartNew(updateTraffic(0)));

                //var updateThread = new Thread(BackgroundUpdateTrafficLog);
                //updateThread.Start();
                //http://www.albahari.com/threading/

                AsyncCallback callbackFunction = ar =>
                {
                    //Excuted when update  complete.
                    var returnNodes = updateTraffic.EndInvoke(ar);
                    if (returnNodes.Count > 0)
                    {
                        Logger.Debug("UpdateTrafficLog: New Log Data return. Update memory.");
                        _trafficNodes = returnNodes;
                    }
                    // Logger.Debug("UpdateTrafficLog Async Complete.");
                };
                IAsyncResult result = updateTraffic.BeginInvoke(callbackFunction, null);
                while (result.IsCompleted == false)
                {
                    Thread.Sleep(250);
                    Console.Write(".");
                }
            }
            else
            {
                
                var returnNodes = updateTraffic();
                if (returnNodes.Count > 0)
                {
                    Logger.Debug("UpdateTrafficLog: New Log Data return. Update memory.");
                    _trafficNodes = returnNodes;
                }
            }
        }

        #endregion UpdateTrafficLog

        #region Call Method

        
        public TrafficNodes GetTrafficNodes()
        {
            return GetTrafficNodes(new TrafficFilter());
        }
        public TrafficNodes GetTrafficNodes(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficNodes: Call GetTrafficNodes ");
            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count == 0) return new TrafficNodes();

            return _trafficNodes.Filter(filter);

        } 
        public List<TrafficGroupView> GetTrafficGroupSummary()
        {
            return GetTrafficGroupSummary(new TrafficFilter());
        }

        public List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficGroupSummary: Call GetTrafficGroupSummary ");

            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count > 0)
            {
                return _trafficNodes.GroupSummary(filter);
            }
            Logger.Error("Something wrong. Cant Get traffic Data.");
            return new List<TrafficGroupView>();
        }

        public List<TrafficGroupIDListView> GetTrafficGroupIdList()
        {
            return GetTrafficGroupIdList(new TrafficFilter());
        }

        public List<TrafficGroupIDListView> GetTrafficGroupIdList(TrafficFilter filter)
        {
            Logger.Debug("GetTrafficGroupIdList: Call GetTrafficGroupIDList ");

            OperationStatus opStatus = InitialTrafficLog();
            if (_trafficNodes.Count > 0)
            {
                return _trafficNodes.Filter(filter)
                    .GroupBy(g => g.GroupId)
                    .Select(g => new TrafficGroupIDListView
                    {
                        GroupID = g.Key,
                        Count = g.Count(),
                        NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                    }).ToList();
            }
            Logger.Error("Something wrong. Cant Get traffic Data.");
            return new List<TrafficGroupIDListView>();
        }

        #endregion Call Method

        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficRepository));

        private readonly LogFileConfiguration _configuration;

        private readonly TrafficEngine _trafficEngine;
        private TrafficNodes _trafficNodes = new TrafficNodes();



        #region Initialize TrafficRepository

        public TrafficRepository()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
            _trafficEngine = new TrafficEngine(_configuration);
        }

        public TrafficRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
            _trafficEngine = new TrafficEngine(configuration);
            //if (Directory.Exists(_configuration.LogFolder))
            //{
            //   // InitialTrafficLog();
            //}
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion Initialize TrafficRepository

        #region InitializeTrafficLog

        private OperationStatus InitialTrafficLog()
        {
            var opStatus = new OperationStatus { Status = true };
            var historyEngine = new TrafficHistoryEngine(_configuration);

            if (_trafficNodes.Count != 0) return opStatus;

            Logger.Debug("InitialTrafficLog: trafficNodes not in memory.");
            var fileHelper = new FileHelper();
            bool async = false;

            if (fileHelper.GetAllFiles(_configuration.CacheFolder,".bin").Any())
            {
                //get from cache.
                //deserialize  
                try
                {
                    TrafficNodeHistory lastCacheData = historyEngine.GetLastHistoryData(_configuration.CacheFolder);
                    if (lastCacheData.TrafficNodes.Any())
                    {
                        _trafficNodes = lastCacheData.TrafficNodes;
                    }
                    async = (_trafficNodes.Count != 0);
                }
                catch (Exception exp)
                {
                    Logger.Error("InitialTrafficLog: Read Cache Error. ", exp);
                }

            }

            //No Data After Read last Cache?
            if (_trafficNodes.IsNull() || !_trafficNodes.Any())
            {
                Logger.Warn("InitialTrafficLog: After Read Cache Data, No TrafficNodes in cache? \n{0}".FormatString(
                    _trafficNodes.ToJson()
                    ));
                Logger.Info("InitialTrafficLog: Try to get data from history file.");
                TrafficNodeHistory lastHistoryData = historyEngine.GetLastHistoryData(_configuration.HistoryFolder);
                if (lastHistoryData.TrafficNodes.Any())
                {
                    Logger.Warn("InitialTrafficLog: Read Cache Data Problem, save last history ");
                    //Save this to Cache.
                    _trafficEngine.SaveCacheFile(lastHistoryData);
                    _trafficNodes = lastHistoryData.TrafficNodes;
                }
                else
                {
                    opStatus.Status = false;
                    opStatus.Message = "InitialTrafficLog: No Traffic History Data in Folder: [{0}].\n Please check Log Folder: [{0}]."
                        .FormatString(
                            _configuration.HistoryFolder,
                            _configuration.LogFolder
                        );
                    Logger.Error(opStatus.Message);
                }
            }
            if (!_trafficNodes.Any()) Logger.Error("InitialTrafficLog: If this is not first time call Repo. Contact to Foreshow with error Log.");

            // Need to Check any new Raw data.
            //update or get new .
            UpdateTrafficLog(false);
            //Already Load
            //Task.WaitAll(TaskList.ToArray());
            return opStatus;
        }

        #endregion InitializeTrafficLog
    }
}