namespace FsWeb.Repository.Netiq.Helpers
{
    #region

    using System;

    using AutoMapper;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsHelper.Netiq.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    using FSHelper.Scom.Model;

    #endregion

    public static class NetiqAutoMapperConfig
    {
        [Obsolete("Memory usage issues. use .ToNetiqConfiguration() ")]
        public static MapperConfiguration Config
        {
            get
            {
                //http://rogeralsing.com/2013/12/01/why-mapping-dtos-to-entities-using-automapper-and-entityframework-is-horrible/
                var innerMapper = new MapperConfiguration(
                    cfg =>
                        {
                            cfg.CreateMap<NetiqConnectorConfiguration, DbSetting>()
                                .ForMember(d => d.Database, o => o.MapFrom(m => m.NetiqDbDatabase))
                                .ForMember(d => d.DataSource, o => o.MapFrom(m => m.NetiqDbDataSource))
                                .ForMember(d => d.IntegratedSecuity, o => o.MapFrom(m => m.NetiqDbIntegratedSerurity))
                                .ForMember(d => d.UserName, o => o.MapFrom(m => m.NetiqDbUsername))
                                .ForMember(
                                    d => d.Password,
                                    o => o.MapFrom(m => m.NetiqDbPassword.Decrypt(null))) //todo: m.ScomDbDataSource
                                //.IgnoreAllNonExisting()
                                .ReverseMap()
                                .ForMember(d => d.NetiqDbPassword, o => o.MapFrom(m => m.Password.Encrypt(null))) //todo:m.DataSource
                                //.IgnoreAllNonExisting()
                                ;
                            //cfg.CreateMap<ScomConnectorConfigView, DbSetting>()
                            //    .ForMember(d => d.Database, o => o.MapFrom(m => m.ScomDbDatabase))
                            //    .ForMember(d => d.DataSource, o => o.MapFrom(m => m.ScomDbDataSource))
                            //    .ForMember(d => d.IntegratedSecuity, o => o.MapFrom(m => m.ScomDbIntegratedSerurity))
                            //    .ForMember(d => d.UserName, o => o.MapFrom(m => m.ScomDbUsername))
                            //    .ForMember(d => d.Password, o => o.MapFrom(m => m.ScomDbPassword))
                            //    //.IgnoreAllNonExisting()
                            //    .ReverseMap()
                                //.IgnoreAllNonExisting()
                                ;
                        });
                var config = new MapperConfiguration(
                    cfg =>
                        {
                            cfg.CreateMap<NetiqConnectorConfiguration, NetiqConfiguration>()
                                .ForMember(
                                    d => d.CacheDatabaseTime,
                                    o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                                .ForMember(
                                    d => d.NetiqDb,
                                    o =>
                                    o.MapFrom(
                                        m => innerMapper.CreateMapper().Map<NetiqConnectorConfiguration, DbSetting>(m)))
                                //.IgnoreAllNonExisting()
                                .ReverseMap()
                                .ForMember(
                                    d => d.CacheDatabaseMinute,
                                    o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                                .ForMember(
                                    d => d.NetiqDbPassword,
                                    o => o.MapFrom(m => m.NetiqDb.Password.Encrypt(null))) // todo: m.ScomDb.DataSource
                                //.IgnoreAllNonExisting()
                                ;
                            //cfg.CreateMap<ScomConnectorConfigView, ScomConfiguration>()
                            //    .ForMember(
                            //        d => d.CacheDatabaseTime,
                            //        o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                            //    .ForMember(
                            //        d => d.ScomDb,
                            //        o =>
                            //        o.MapFrom(
                            //            m => innerMapper.CreateMapper().Map<ScomConnectorConfigView, DbSetting>(m)))
                            //    //.IgnoreAllNonExisting()
                            //    .ReverseMap()
                            //    .ForMember(
                            //        d => d.CacheDatabaseMinute,
                            //        o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                            //    //.IgnoreAllNonExisting()
                            //    ;
                            //cfg.CreateMap<ScomConnectorConfiguration, ScomConnectorConfigView>()
                            //    //.ForMember(d => d.ScomDbPassword, o => o.MapFrom(m => m.ScomDbPassword.Decrypt(m.ScomDbDataSource)))
                            //    //.IgnoreAllNonExisting()
                            //    .ReverseMap()
                            //    //.ForMember(d =>d.ScomDbPassword, o => o.MapFrom(m => m.ScomDbPassword.Encrypt(m.ScomDbDataSource)))
                            //    //.IgnoreAllNonExisting()
                                ;
                        });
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