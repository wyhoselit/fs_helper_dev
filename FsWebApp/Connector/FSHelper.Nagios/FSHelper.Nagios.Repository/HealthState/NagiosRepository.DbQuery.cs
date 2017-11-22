using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Nagios.Model;

namespace FSHelper.Nagios.Repository
{
    public partial class NagiosRepository
    {
        public IList<NagiosDbServiceGroups> GetTopServiceGroups()
        {
            try
            {
                var query = (from g in DataContext.NagiosServiceGroups
                    join gm in DataContext.NagiosServiceGroupMembers
                        on new
                        {
                            g.ServiceGroupId,
                            g.InstanceId
                        } equals new
                        {
                            gm.ServiceGroupId,
                            gm.InstanceId
                        }
                    select new
                    {
                        Group = g,
                        GroupMember = gm
                    });
                var groups = query
                    .ToList()
                    .GroupBy(g => new
                    {
                        g.GroupMember.ServiceObjectId,
                        g.GroupMember.InstanceId
                    })
                    .Select(
                        gl => new NagiosDbServiceGroups
                        {
                            ServiceObjectId = gl.Key.ServiceObjectId,
                            InstanceId = gl.Key.InstanceId,
                            Groups = gl.Select(s => s.Group.ServiceGroupAlias)
                                .Distinct()
                                .OrderBy(s => s)
                                .JoinFormat(";", "") + ";",
                            Group = gl.Select(s => s.Group.ServiceGroupAlias)
                                .Distinct()
                                .ToList()
                        }
                    ).ToList();
                return groups;
            }
            catch (Exception exp)
            {
                var setting = _nagiosConfiguration;
                setting.Mysql.Password = _nagiosConfiguration.Mysql.Password.Encrypt();
                Logger.Error(
                    $"Mysql Query Error. {setting.ToJsonNullIgnore(JsonFormatting.Indented)}",
                    exp);
            }
            return new List<NagiosDbServiceGroups>();
        }

        public IList<NagiosDbHostGroups> GetTopHostGroups()
        {
            try
            {
                var query = (from g in DataContext.NagiosHostGroups
                    join gm in DataContext.NagiosHostgroupMembers
                        on new
                        {
                            g.HostGroupId,
                            g.InstanceId
                        } equals new
                        {
                            gm.HostGroupId,
                            gm.InstanceId
                        }
                    select new
                    {
                        Group = g,
                        GroupMember = gm
                    });
                var groups = query
                    .ToList()
                    .GroupBy(g => new
                    {
                        g.GroupMember.HostObjectId,
                        g.GroupMember.InstanceId
                    })
                    .Select(
                        gl => new NagiosDbHostGroups
                        {
                            HostObjectId = gl.Key.HostObjectId,
                            InstanceId = gl.Key.InstanceId,
                            Groups = gl.Select(s => s.Group.GroupAlias)
                                .Distinct()
                                .OrderBy(s => s)
                                .JoinFormat(";", "") + ";",
                            Group = gl.Select(s => s.Group.GroupAlias)
                                .Distinct()
                                .ToList()
                        }
                    ).ToList();
                return groups;
            }
            catch (Exception exp)
            {
                var setting = _nagiosConfiguration;
                setting.Mysql.Password = _nagiosConfiguration.Mysql.Password.Encrypt();
                Logger.Error(
                    $"Mysql Query Error. {setting.ToJsonNullIgnore(JsonFormatting.Indented)}",
                    exp);
            }
            return new List<NagiosDbHostGroups>();
        }
    }
}