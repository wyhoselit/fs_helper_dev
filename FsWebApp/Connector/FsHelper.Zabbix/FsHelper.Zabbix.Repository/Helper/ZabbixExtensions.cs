using Foreshow.Helper;
using FsHelper.Zabbix.Models;

namespace FsHelper.Zabbix.Repository.Helper
{
    public static class ZabbixExtensions
    {
        public static string ToConnectionString(this MysqlDbSetting dbSetting)
        {
            //https://www.connectionstrings.com/mysql/
            return "server={0};port={1};database={2};uid={3};Pwd={4};".FormatString(
                dbSetting.Server, dbSetting.Port, dbSetting.Database, dbSetting.UserName, dbSetting.Password
                );
        }
    }
}