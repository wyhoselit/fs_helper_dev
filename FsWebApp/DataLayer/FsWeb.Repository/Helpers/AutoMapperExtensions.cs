using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository.Helpers
{
    using AutoMapper;

    public static class AutoMapperExtensions
    {
        ///http://stackoverflow.com/questions/4367591/automapper-how-to-ignore-all-destination-members-except-the-ones-that-are-mapp
        /// CreateMap<Source, Destination>()
        ///    .IgnoreAllUnmapped()
        ///    .ForMember(d => d.Text, o => o.MapFrom(s => s.Name))
        ///    .ForMember(d => d.Value, o => o.MapFrom(s => s.Id));
        public static IMappingExpression<TSource, TDest> IgnoreAllUnmapped<TSource, TDest>(this IMappingExpression<TSource, TDest> expression)
        {
            expression.ForAllMembers(opt => opt.Ignore());
            return expression;
        }

        ///http://stackoverflow.com/questions/954480/automapper-ignore-the-rest/6474397#6474397
        ///http://stackoverflow.com/questions/8663771/how-to-use-ignore-globally-in-automapper
        public static IMappingExpression<TSource, TDestination>
                IgnoreAllNonExisting<TSource, TDestination>
            (this IMappingExpression<TSource, TDestination> expression)
        {
            var sourceType = typeof(TSource);
            var destinationType = typeof(TDestination);
            var existingMaps = Mapper.Configuration.GetAllTypeMaps().First(x => x.SourceType.Equals(sourceType) && x.DestinationType.Equals(destinationType));
            foreach (var property in existingMaps.GetUnmappedPropertyNames())
            {
                expression.ForMember(property, opt => opt.Ignore());
            }
            return expression;
        }
    }
}
