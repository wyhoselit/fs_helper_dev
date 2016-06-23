using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsWeb.Models;
using FsWeb.Models.ViewModels;

namespace FsWeb.Repository.SiteScope.Helpers
{
    public static class SitescopeAutoMapperConfig
    {
        public static MapperConfiguration Config
        {
            get
            {
                var config = new MapperConfiguration(
                    cfg =>
                    {
                        cfg.CreateMap<SitescopeConnectorConfigView, SitescopeConnectorConfiguration>()
                            //.ForMember(d => d.Password,
                            //o => o.MapFrom(m => m.Password.Decrypt(null))
                            //)
                            .ReverseMap()
                        //.ForMember(
                        //    d => d.Password,
                        //    o => o.MapFrom(m => m.Password.Encrypt(null))
                        //)
                        ;
                        cfg.CreateMap<SiteScopeConfiguration, SitescopeConnectorConfiguration>()
                            .ForMember(d => d.Password,
                            o => o.MapFrom(m => m.Password.Encrypt(null))
                                )
                            .ForMember(d => d.Server,
                            o => o.MapFrom(m => m.ApiUrl)
                                )
                            .ReverseMap()
                            .ForMember(
                                d => d.Password,
                                o => o.MapFrom(m => m.Password.Decrypt(null))
                                )
                           .ForMember(d => d.ApiUrl,
                            o => o.MapFrom(m => m.Server)
                                )
                                ;
                        

                    });

                return config;
            }
        }

        public static IMapper Mapper => Config.CreateMapper();
    }
}
