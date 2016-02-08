using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository.Scom.Helpers
{
    using System.Data.Entity.Infrastructure;

    using AutoMapper;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    using FSHelper.Scom.Model;

    public static class ScomAutoMapperConfig
    {
        public static MapperConfiguration Config
        {
            get
            {
                var innerMapper = new MapperConfiguration(
                    cfg =>
                        {
                            cfg.CreateMap<ScomConnectorConfiguration, DbSetting>()
                                    .ForMember(d => d.Database, o => o.MapFrom(m => m.ScomDbDatabase))
                                .ForMember(d => d.DataSource, o => o.MapFrom(m => m.ScomDbDataSource))
                                .ForMember(d => d.IntegratedSecuity, o => o.MapFrom(m =>m.ScomDbIntegratedSerurity))
                                .ForMember(d => d.UserName, o => o.MapFrom(m => m.ScomDbUsername))
                                .ForMember(d => d.Password, o => o.MapFrom(m => m.ScomDbPassword.Decrypt(m.ScomDbDataSource)))
                                .ReverseMap()
                                .ForMember(d => d.ScomDbPassword, o => o.MapFrom(m => m.Password.Encrypt(m.DataSource)));
                            cfg.CreateMap<ScomConnectorConfigView, DbSetting>()
                                .ForMember(d => d.Database, o => o.MapFrom(m => m.ScomDbDatabase))
                                .ForMember(d => d.DataSource, o => o.MapFrom(m => m.ScomDbDataSource))
                                .ForMember(d => d.IntegratedSecuity, o => o.MapFrom(m => m.ScomDbIntegratedSerurity))
                                .ForMember(d => d.UserName, o => o.MapFrom(m => m.ScomDbUsername))
                                .ForMember(d => d.Password, o => o.MapFrom(m => m.ScomDbPassword))
                                .ReverseMap()
                                ;
                        }
                    );
                var config = new MapperConfiguration(
                    cfg =>
                        {
                            cfg.CreateMap<ScomConnectorConfiguration, ScomConfiguration>()
                                .ForMember(
                                    d => d.CacheDatabaseTime,
                                    o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                                    .ForMember(d => d.ScomDb,
                                    o => o.MapFrom(m => innerMapper
                                                                            .CreateMapper()
                                                                            .Map<ScomConnectorConfiguration, DbSetting>
                                                                            (m)))
                                    .ReverseMap()
                                    .ForMember(d => d.CacheDatabaseMinute,o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                                    .ForMember(d => d.ScomDbPassword, o => o.MapFrom(m => m.ScomDb.Password.Encrypt(m.ScomDb.DataSource)))
                                    ;
                            cfg.CreateMap<ScomConnectorConfigView, ScomConfiguration>()
                                .ForMember(
                                    d => d.CacheDatabaseTime,
                                    o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                                    .ForMember(d => d.ScomDb,
                                    o => o.MapFrom(m => innerMapper
                                                                            .CreateMapper()
                                                                            .Map<ScomConnectorConfigView, DbSetting>
                                                                            (m)))
                                    .ReverseMap()
                                    .ForMember(d => d.CacheDatabaseMinute, o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                                    ;
                            cfg.CreateMap<ScomConnectorConfiguration, ScomConnectorConfigView>()
                                .ForMember(d => d.ScomDbPassword, o => o.MapFrom(m => m.ScomDbPassword.Decrypt(m.ScomDbDataSource)))
                                .ReverseMap()
                                .ForMember(d =>d.ScomDbPassword, o => o.MapFrom(m => m.ScomDbPassword.Encrypt(m.ScomDbDataSource)));

                        }
                    
                    );
                return config;
            }
            
        }
        public static IMapper Mapper
        {
            get
            {
                return Config.CreateMapper();
            }
        }

    }
}
