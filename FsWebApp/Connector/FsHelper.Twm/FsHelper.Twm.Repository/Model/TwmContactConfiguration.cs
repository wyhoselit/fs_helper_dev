using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using log4net;

namespace FsHelper.Twm.Repository.Model
{
    public class TwmContactConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private TimeSpan _cacheDbTime;
        private string _repositoryDbPath;

        public TwmContactConfiguration()
        {
            _repositoryDbPath = Path.Combine(GetRootPath(),"App_Data", "TWM_Contact.db");
            _cacheDbTime = TimeSpan.FromHours(1);
        }

        public static string GetRootPath()
        {
            // This is similar to the Self/Wcf Host FileSystemRootPathProvider
            var assembly =
                Assembly.GetEntryAssembly() ??
                Assembly.GetExecutingAssembly();

            var assemblyPath =
                Path.GetDirectoryName(assembly.Location) ??
                Environment.CurrentDirectory;

            // We want to move two directories up (to the project root).
            // Nancy does not allow relative paths for static content,
            // so we make sure we have an absolute path using GetFullPath()
            var rootPath =
                Path.GetFullPath(Path.Combine(assemblyPath));
            //Path.Combine(assemblyPath, "..", "..")
            //Logger.Debug("Server Root Path: " + rootPath);
            return rootPath;
        }

        public string RepositoryDbPath
        {
            get
            {
                return _repositoryDbPath;
            }
            set
            {
                SetPropertyField("RepositoryDbPath", ref _repositoryDbPath, value);
            }
        }

        public TimeSpan CacheDatabaseTime
        {
            get { return _cacheDbTime; }
            set { SetPropertyField("CacheDatabaseTime", ref _cacheDbTime, value); }
        }

        #region PropertyChanged

        /// <summary>
        ///     The on property changed.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        /// <summary>
        ///     The set property field.
        /// </summary>
        /// <param name="propertyName">
        ///     The property name.
        /// </param>
        /// <param name="field">
        ///     The field.
        /// </param>
        /// <param name="newValue">
        ///     The new value.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        ///     The property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}