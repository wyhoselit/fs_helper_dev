using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsHelper.Zabbix.Models;

namespace FsHelper.Zabbix.Repository
{
    public partial interface IZabbixRepository
    {
        ZabbixHealthStateDataViews GetAllHealhStateDataViews();
        Task<ZabbixHealthStateDataViews> GetAllHealhStateDataViewsAsync();
    }
}
