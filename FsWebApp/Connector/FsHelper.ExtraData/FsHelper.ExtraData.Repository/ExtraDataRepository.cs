using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.ExtraData.Model;
using log4net;

namespace FsHelper.ExtraData.Repository
{
    public partial  class ExtraDataRepository :IExtraDataRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData;

        public ExtraDataRepository()
            : this (new ExtraDataConfiguration(), null)
        {
            
        }

        public ExtraDataRepository(ExtraDataConfiguration config, ICache memCache)
        {

            if (config.IsNull())
            {
                Logger.Error("ExtraDataRepository: configuration is null.");
                throw new ArgumentException("Configuration is not defined.");
            }
            ExtraDataConfiguration = config;

            _cacheData = memCache ?? new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");
        }
        public virtual string AssemblyFileVersion
        {
            get { return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion; }
        }

        public OperationStatus RepoOperationStaus { get; } = new OperationStatus() {Status = true};

        public ExtraDataConfiguration ExtraDataConfiguration { get; }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.Debug($"ExtraDataRepository: disposing");
                Dispose();
            }
        }
        public void Dispose()
        {
            Logger.Debug($"ExtraDataRepository: Dispose");
            if (_cacheData != null)
            {
                _cacheData.Dispose();
                _cacheData = null;
            }
            //Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
