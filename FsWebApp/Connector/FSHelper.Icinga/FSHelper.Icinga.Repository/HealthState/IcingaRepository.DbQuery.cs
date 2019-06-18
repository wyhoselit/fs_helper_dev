using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Icinga.Model;

namespace FSHelper.Icinga.Repository
{
    public partial class IcingaRepository
    {
        public IList<IcingaDbServiceGroups> GetTopServiceGroups()
        {
            try
            {
                var serviceGroups = DataContext.Database.SqlQuery<IcingaServiceGroups>(@"select servicegroup_id as ServiceGroupId
            ,instance_id as InstanceId
            ,config_type as ConfigType
            ,servicegroup_object_id as ServiceGroupObjectId
            ,CONVERT(CAST(alias as BINARY) USING utf8) as ServiceGroupAlias
            from icinga_servicegroups").ToList();
                var serviceGroupMembers = DataContext.IcingaServiceGroupMembers.ToList();

                var query = (from g in serviceGroups
                             join gm in serviceGroupMembers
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
                var groups = query.ToList()
                    .GroupBy(g => new
                    {
                        g.GroupMember.ServiceObjectId,
                        g.GroupMember.InstanceId
                    })
                    .Select(
                        gl => new IcingaDbServiceGroups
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
                var setting = _icingaConfiguration;
                setting.Mysql.Password = _icingaConfiguration.Mysql.Password.Encrypt();
                Logger.Error(
                    $"Mysql Query Error. {setting.ToJsonNullIgnore(JsonFormatting.Indented)}",
                    exp);
            }
            return new List<IcingaDbServiceGroups>();
        }

        public IList<IcingaDbHostGroups> GetTopHostGroups()
        {
            try
            {
                var hostGroup = DataContext.Database.SqlQuery<IcingaHostGroups>(@"select hostgroup_id as HostGroupId,
            instance_id as InstanceId
            ,hostgroup_object_id as HostGroupObjectId
            ,CONVERT(CAST(alias as BINARY) USING utf8) as GroupAlias
            from icinga_hostgroups")
                    .ToList();
                var hostGroupMembers = DataContext.IcingaHostgroupMembers.ToList();
                var query = (from g in hostGroup
                             join gm in hostGroupMembers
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
                var groups = query.ToList()
                    .GroupBy(g => new
                    {
                        g.GroupMember.HostObjectId,
                        g.GroupMember.InstanceId
                    })
                    .Select(
                        gl => new IcingaDbHostGroups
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
                var setting = _icingaConfiguration;
                setting.Mysql.Password = _icingaConfiguration.Mysql.Password.Encrypt();
                Logger.Error(
                    $"Mysql Query Error. {setting.ToJsonNullIgnore(JsonFormatting.Indented)}",
                    exp);
            }
            return new List<IcingaDbHostGroups>();
        }
    }
}