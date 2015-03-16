#region

using System;
using AutoMapper;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class LogStatusRawAutoMapProfile : Profile
    {
        protected override void Configure()
        {
            //http://stackoverflow.com/questions/6825244/where-to-place-automapper-createmaps
            //http://www.codearsenal.net/2012/12/csharp-object-to-object-mapping-automapper.html#.VO6PUVS3uko
            //http://stackoverflow.com/questions/12855018/assigning-null-value-to-nullabledatetime-with-single-line-if

            Mapper.CreateMap<LogStatusRawFormat, LogStatusNode>()
                .ForMember(dest => dest.StartTime,
                    m => m.MapFrom(v => v.StartTime.Convert<DateTime>()))
                .ForMember(dest => dest.EndTime,
                    m => m.MapFrom(v =>
                        (!v.EndTime.IsEmpty())
                            ? v.EndTime.Convert<DateTime>()
                            : (DateTime?) null))
                ;
        }
    }
}