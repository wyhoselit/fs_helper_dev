namespace FsWeb.Models
{
    #region

    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("WebAppRepositoryConfig")]
    public class WebAppRepositoryConfig
    {
        private string _webAppRepositoryDbPath;

        private string _webAppCachePath;

        private long _dbCacheMinute;

        private long _updateCacheSecond;

        private bool _autoCacheStart;


        public WebAppRepositoryConfig()
        {
            //NagiosConfigurations = new List<NagiosConnectorConfiguration>();
            _updateCacheSecond = 60;
            _autoCacheStart = false;
        }

        [Key]
        public int Id { get; set; }

        public string WebAppRepositoryDbPath
        {
            get
            {
                return _webAppRepositoryDbPath;
            }
            set
            {
                SetPropertyField("WebAppRepositoryDbPath", ref _webAppRepositoryDbPath, value);
            }
        }

        public string WebAppCachePath
        {
            get
            {
                return _webAppCachePath;
            }
            set
            {
                SetPropertyField("WebAppCachePath", ref _webAppCachePath, value);
            }
        }


        public bool AutoCacheStart
        {
            get
            {
                return _autoCacheStart;
            }
            set
            {
                SetPropertyField("AutoCacheStart", ref _autoCacheStart, value);
            }
        }

        public long UpdateCacheSecond
        {
            get
            {
                return _updateCacheSecond;
            }
            set
            {
                SetPropertyField("UpdateCacheSecond", ref _updateCacheSecond, value);
            }
        }


        //http://stackoverflow.com/questions/8503825/what-is-the-correct-sql-type-to-store-a-net-timespan-with-values-240000

        public long DbCacheMinute
        {
            get
            {
                return _dbCacheMinute;
            }
            set
            {
                SetPropertyField("DbCacheMinute", ref _dbCacheMinute, value);
            }
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            //http://stackoverflow.com/questions/2246777/raise-an-event-whenever-a-propertys-value-changed
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}