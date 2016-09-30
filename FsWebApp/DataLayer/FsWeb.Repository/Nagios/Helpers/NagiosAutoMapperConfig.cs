namespace FsWeb.Repository.Nagios.Helpers
{
    using System;

    using AutoMapper;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Model;

    public static class NagiosAutoMapperConfig
    {
        [Obsolete("Memory Usage issues.")]
        public static MapperConfiguration Config
        {
            get
            {
                //http://cpratt.co/using-automapper-getting-started/
                //https://github.com/AutoMapper/AutoMapper/wiki/Custom-value-resolvers
                //https://github.com/AutoMapper/AutoMapper/wiki/Getting-started
                //https://lostechies.com/jimmybogard/2016/01/21/removing-the-static-api-from-automapper/
                var innerMapper = new MapperConfiguration(
                    cfg =>
                    {
                       cfg.CreateMap<MysqlDbSetting, NagiosConnectorConfiguration>()
                                .ForMember(dto => dto.MysqlServer, opt => opt.MapFrom(m => m.Server))
                                .ForMember(dto => dto.MysqlDatabase, opt => opt.MapFrom(m => m.Database))
                                .ForMember(dto => dto.MysqlPort, opt => opt.MapFrom(m => m.Port))
                                .ForMember(dto => dto.MysqlUsername, opt => opt.MapFrom(m => m.UserName))
                                .ForMember(dto => dto.MysqlPassword, opt => opt.MapFrom(m => m.Password.Encrypt(null)))
                            .ReverseMap()
                                .ForMember(dto => dto.Server, opt => opt.MapFrom(m => m.MysqlServer))
                                .ForMember(dto => dto.Database, opt => opt.MapFrom(m => m.MysqlDatabase))
                                .ForMember(dto => dto.Port, opt => opt.MapFrom(m => m.MysqlPort))
                                .ForMember(dto => dto.UserName, opt => opt.MapFrom(m => m.MysqlUsername))
                                .ForMember(dto => dto.Password, opt => opt.MapFrom(m => m.MysqlPassword.Decrypt(null)));
                        cfg.CreateMap<MysqlDbSetting, NagiosConnectorConfigView>()
                                .ForMember(dto => dto.MysqlServer, opt => opt.MapFrom(m => m.Server))
                                .ForMember(dto => dto.MysqlDatabase, opt => opt.MapFrom(m => m.Database))
                                .ForMember(dto => dto.MysqlPort, opt => opt.MapFrom(m => m.Port))
                                .ForMember(dto => dto.MysqlUsername, opt => opt.MapFrom(m => m.UserName))
                                .ForMember(dto => dto.MysqlPassword, opt => opt.MapFrom(m => m.Password))
                                .ReverseMap()
                            .ForMember(d => d.Server, o => o.MapFrom(m => m.MysqlServer))
                            .ForMember(d => d.Database, o => o.MapFrom(m => m.MysqlDatabase))
                            .ForMember(d => d.Port, o => o.MapFrom(m => m.MysqlPort))
                            .ForMember(d => d.UserName, o => o.MapFrom(m => m.MysqlUsername))
                            .ForMember(d => d.Password, o => o.MapFrom(m => m.MysqlPassword))
                            //.ForAllMembers(d => d.Ignore())
                            ;
                        
                    }

                    );

                var config = new MapperConfiguration(
                    cfg =>
                        {
                            cfg.CreateMap<NagiosConnectorConfiguration, NagiosConnectorConfigView>()
                                //.ForMember(d => d.MysqlPassword, o => o.MapFrom(m => m.MysqlPassword.Decrypt(null)))
                                .ForMember(d => d.ConfigId, o => o.Ignore())
                                .ReverseMap()
                                //.ForMember(d => d.MysqlPassword, o => o.MapFrom(m => m.MysqlPassword.Encrypt(null)))
                                ;
                       
                        cfg.CreateMap<NagiosConnectorConfiguration, NagiosConfiguration>()
                            .ForMember(d => d.CacheDatabaseTime, o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                            .ForMember(d => d.Mysql, o =>
                                                                    o.MapFrom(
                                                                    m => innerMapper.CreateMapper().Map<NagiosConnectorConfiguration, MysqlDbSetting>(m))
                                                                    )
                            .ForMember(d => d.CacheFileName, o => o.Ignore())
                            .ReverseMap()
                            .ForMember(d => d.CacheDatabaseMinute, o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                            .ForMember(d => d.MysqlPassword, o => o.MapFrom(m => m.Mysql.Password.Encrypt(null)))
                            ;
                        cfg.CreateMap<NagiosConnectorConfigView, NagiosConfiguration>()
                            .ForMember(
                                d => d.CacheDatabaseTime,
                                    o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                                .ForMember(d => d.Mysql, o =>
                                        o.MapFrom(
                                        m => innerMapper.CreateMapper().Map<NagiosConnectorConfigView, MysqlDbSetting>(m))
                                    )
                                    .ForMember(d => d.CacheFileName, o => o.Ignore())
                                    .ForMember(d => d.NagiosCachePath , o => o.Ignore())
                            .ReverseMap()
                            .ForMember(d => d.CacheDatabaseMinute, o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                           
                            ;

                    }

                    );
                return config;
            }
        }

        public static IMapper Mapper
        {
            get
            {
                return NagiosAutoMapperConfig.Config.CreateMapper();
            }
       
        }
    }
}
