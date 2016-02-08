namespace FsWeb.Repository.Nagios.Helpers
{
    using System;

    using AutoMapper;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Repository.Models;

    public static class NagiosAutoMapperConfig
    {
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
                        cfg.CreateMap<MySqlDbSetting, FsNagiosConfiguration>()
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
                        cfg.CreateMap<MySqlDbSetting, NagiosConnectorConfiguration>()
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
                        cfg.CreateMap<MySqlDbSetting, NagiosConnectorConfigView>()
                                .ForMember(dto => dto.MysqlServer, opt => opt.MapFrom(m => m.Server))
                                .ForMember(dto => dto.MysqlDatabase, opt => opt.MapFrom(m => m.Database))
                                .ForMember(dto => dto.MysqlPort, opt => opt.MapFrom(m => m.Port))
                                .ForMember(dto => dto.MysqlUsername, opt => opt.MapFrom(m => m.UserName))
                                .ForMember(dto => dto.MysqlPassword, opt => opt.MapFrom(m => m.Password))
                            .ReverseMap();

                    }

                    );

                var config = new MapperConfiguration(
                    cfg =>
                        {
                            cfg.CreateMap<NagiosConnectorConfiguration, NagiosConnectorConfigView>()
                                .ForMember(d => d.MysqlPassword, o => o.MapFrom(m => m.MysqlPassword.Decrypt(null)))
                                .ReverseMap()
                                .ForMember(d => d.MysqlPassword, o => o.MapFrom(m => m.MysqlPassword.Encrypt(null)));
                            
                        cfg.CreateMap<NagiosConnectorConfiguration, FsNagiosConfiguration>()
                                .ForMember(d => d.CacheDatabaseTime,
                                    o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                                .ReverseMap()
                                .ForMember(d => d.CacheDatabaseMinute, o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                               .IgnoreAllSourcePropertiesWithAnInaccessibleSetter()
                               ;

                        cfg.CreateMap<NagiosConnectorConfiguration, NagiosConfiguration>()
                            .ForMember(d => d.CacheDatabaseTime, o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                            .ForMember(d => d.MySql, o =>
                                                                    o.MapFrom(
                                                                    m => innerMapper.CreateMapper().Map<NagiosConnectorConfiguration, MySqlDbSetting>(m))
                                                                    )
                            .ReverseMap()
                            .ForMember(d => d.CacheDatabaseMinute, o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                            .ForMember(d => d.MysqlPassword, o => o.MapFrom(m => m.MySql.Password.Encrypt(null)))
                            ;
                        cfg.CreateMap<NagiosConnectorConfigView, NagiosConfiguration>()
                            .ForMember(
                                d => d.CacheDatabaseTime,
                                o => o.MapFrom(m => TimeSpan.FromMinutes(m.CacheDatabaseMinute)))
                                .ForMember(d => d.MySql, o =>
                                        o.MapFrom(
                                        m => innerMapper.CreateMapper().Map<NagiosConnectorConfigView, MySqlDbSetting>(m))
                                    )
                            .ReverseMap()
                            .ForMember(d => d.CacheDatabaseMinute, o => o.MapFrom(m => m.CacheDatabaseTime.TotalMinutes))
                           ;

                        cfg.CreateMap<FsNagiosConfiguration, NagiosConfiguration>()
                            .ForMember(d => d.MySql, o =>
                                                                o.MapFrom(
                                                                m => innerMapper.CreateMapper().Map<FsNagiosConfiguration, MySqlDbSetting>(m))
                                                                ).IgnoreAllPropertiesWithAnInaccessibleSetter()
                            .ReverseMap()
                            .ForMember(d => d.MysqlPassword, o => o.MapFrom(m => m.MySql.Password.Encrypt(null)))
                            .IgnoreAllPropertiesWithAnInaccessibleSetter()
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
