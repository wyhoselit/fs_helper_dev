using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace Foreshow.Helper.FET.Model
{
    public static class AutoMapperConfiguration
    {
        public static void Configuration()
        {
            ////http://stackoverflow.com/questions/6825244/where-to-place-automapper-createmaps
           
            Mapper.Initialize(cfg =>
            {
                cfg.AddProfile(new TrafficRawAutoMapProfile());
                cfg.AddProfile(new LogStatusRawAutoMapProfile()); 
            });
        }
    }
}
