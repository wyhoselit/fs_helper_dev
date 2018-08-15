using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Foreshow.Helper;
using log4net;

namespace FsHelper.Zabbix.Models
{
    public class ZabbixConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private MysqlDbSetting _mysqlDb = new MysqlDbSetting();

        public ZabbixConfiguration() :
            this(string.Empty, 0, string.Empty, string.Empty, string.Empty)
        {
        }

        public ZabbixConfiguration(string mysqlServer, int port, string mysqlDatabase, string username, string password)
        {
            _mysqlDb = new MysqlDbSetting
            {
                Server = mysqlServer,
                Database = mysqlDatabase,
                UserName = username,
                Password = password,
                Port = port
            };
            _mysqlDb.PropertyChanged += MysqlDb_Changed;
        }

        public MysqlDbSetting Mysql
        {
            get { return _mysqlDb; }
            set { SetPropertyField("Mysql", ref _mysqlDb, value); }
        }

        private void MysqlDb_Changed(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(new PropertyChangedEventArgs("MysqlDb"));
        }

        public virtual string GetConfigId()
        {
            return "{0}-{1}-{2}-{3}".FormatString(
                Mysql.Server,
                Mysql.Port,
                Mysql.Database,
                Mysql.UserName);
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            //http://stackoverflow.com/questions/2246777/raise-an-event-whenever-a-propertys-value-changed
            var handler = PropertyChanged;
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