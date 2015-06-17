#region

using System;
using AutoMapper;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Obsolete]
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