// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficRawAutoMapProfile.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic raw auto map profile.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;

    using AutoMapper;

    #endregion

    /// <summary>
    /// The traffic raw auto map profile.
    /// </summary>
    [Obsolete]
    public class TrafficRawAutoMapProfile : Profile
    {
        /// <summary>
        /// The configure.
        /// </summary>
        protected override void Configure()
        {
            // http://stackoverflow.com/questions/6825244/where-to-place-automapper-createmaps
            // http://www.codearsenal.net/2012/12/csharp-object-to-object-mapping-automapper.html#.VO6PUVS3uko
            Mapper.CreateMap<TrafficLogRawFormat, TrafficNode>()
                .ForMember(dest => dest.NetworkNodeId, m => m.MapFrom(v => v.Id))
                .ForMember(dest => dest.GroupId, m => m.MapFrom(v => v.Group.GetFileName("~")))
                .ForMember(dest => dest.ResourceDisplaySpeed, m => m.MapFrom(v => v.ResourceDisplaySpeed))
                .ForMember(dest => dest.Time, m => m.MapFrom(v => v.Time.Convert<DateTime>()))
                .ForMember(dest => dest.CpuLoading, m => m.MapFrom(v => v.CpuLoading.TryGetDouble()))
                .ForMember(dest => dest.MemoryLoading, m => m.MapFrom(v => v.MemoryLoading.TryGetDouble()))
                .ForMember(dest => dest.InterfaceInboundPPS, m => m.MapFrom(v => v.InterfaceInboundPPS.TryGetDouble()))
                .ForMember(
                    dest => dest.InterfaceOutboundPPS, 
                    m => m.MapFrom(v => v.InterfaceOutboundPPS.TryGetDouble()))
                .ForMember(
                    dest => dest.UniversalInboundErrorPDU, 
                    m => m.MapFrom(v => v.UniversalInboundErrorPDU.TryGetDouble()))
                .ForMember(
                    dest => dest.UniversalOutboundErrorPDU, 
                    m => m.MapFrom(v => v.UniversalOutboundErrorPDU.TryGetDouble()))
                .ForMember(
                    dest => dest.UniversalThroughputInboundBPS, 
                    m => m.MapFrom(v => v.UniversalThroughputInboundBPS.TryGetDouble()))
                .ForMember(
                    dest => dest.UniversalThroughputOutboundBPS, 
                    m => m.MapFrom(v => v.UniversalThroughputOutboundBPS.TryGetDouble()))
                .ForMember(dest => dest.JuniperUtilAvgCpu, m => m.MapFrom(v => v.JuniperUtilAvgCpu.TryGetDouble()))
                .ForMember(dest => dest.JuniperUtilAvgMem, m => m.MapFrom(v => v.JuniperUtilAvgMem.TryGetDouble()))
                .ForMember(
                    dest => dest.JuniperFlowsAvgCurrent, 
                    m => m.MapFrom(v => v.JuniperFlowsAvgCurrent.TryGetDouble()))
                .ForMember(
                    dest => dest.GenericUptime,
                    m => m.MapFrom(v => v.GenericUptime))
                .ForMember(
                    dest => dest.GenericAdminStatus,
                    m => m.MapFrom(v => v.GenericAdminStatus))
                .ForMember(
                    dest => dest.SpecificOperStatus,
                    m => m.MapFrom(v => v.SpecificOperStatus))
                .ForMember(
                    dest => dest.SpecificJuniperReRole,
                    m => m.MapFrom(v => v.SpecificJuniperReRole))
                .ForMember(
                    dest => dest.SpecificCiscoRedunMbrMode,
                    m => m.MapFrom(v => v.SpecificCiscoRedunMbrMode)
                )
                    ;
        }
    }
}