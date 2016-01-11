using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Repository.Helper
{
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Model;

    using log4net;
    using log4net.Repository.Hierarchy;

    public static class FsDashboardQueryExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The fs dashboard filter.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public static T FsDashboardFilter<T>(this FsDashboardQuery dashBoardQuery) where T : class
        {
            var thisT = (T)Activator.CreateInstance(typeof(T), null);
            var query = dashBoardQuery.Query;
            // Logger.Debug("FsDashboardFilter Query String:" + query);
            if (query.IsEmpty())
            {
                return thisT;
            }

            if (!query.Contains("?"))
            {
                return thisT;
            }

            if (query.GetController() == DashboardController.HealthState)
            {
                return dashBoardQuery.GetFsDbHealthStateFilter() as T;
            }

            if (query.GetController() == DashboardController.Performance)
            {
                return dashBoardQuery.GetFsDbPerformanceFilter() as T;
            }
            return thisT;
        }

        public static FsDbHealthStateFilter GetFsDbHealthStateFilter(this FsDashboardQuery dashboardQuery)
        {
            //http://stackoverflow.com/questions/824802/c-how-to-get-all-public-both-get-and-set-string-properties-of-a-type
                var filter = new FsDbHealthStateFilter();
                filter.MonitorName = dashboardQuery.GetQueryValue("servicename|rulename:");
                filter.HostAlias = dashboardQuery.GetQueryValue("alias|a");


                PropertyInfo[] properties = typeof(FsDbHealthStateFilter).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (PropertyInfo p in properties)
                {
                    // Only work with strings
                    if (p.PropertyType != typeof(string)) { continue; }

                    // If not writable then cannot null it; if not readable then cannot check it's value
                    if (!p.CanWrite || !p.CanRead) { continue; }

                    MethodInfo mget = p.GetGetMethod(false);
                    MethodInfo mset = p.GetSetMethod(false);

                    // Get and set methods have to be public
                    if (mget == null) { continue; }
                    if (mset == null) { continue; }
                    var queryValue = dashboardQuery.GetQueryValue(p.Name);
                    if(queryValue.IsEmpty()){ continue;}
                    p.SetValue(filter, queryValue);
                }
            
                return filter;
        }

        public static FsDbPerformanceFilter GetFsDbPerformanceFilter(this FsDashboardQuery dashboardQuery)
        {
            //http://stackoverflow.com/questions/824802/c-how-to-get-all-public-both-get-and-set-string-properties-of-a-type
            var filter = new FsDbPerformanceFilter();
            filter.MonitorName = dashboardQuery.GetQueryValue("servicename|rulename:");
            filter.HostAlias = dashboardQuery.GetQueryValue("alias|a");


            PropertyInfo[] properties = typeof(FsDbPerformanceFilter).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo p in properties)
            {
                // Only work with strings
                if (p.PropertyType != typeof(string)) { continue; }

                // If not writable then cannot null it; if not readable then cannot check it's value
                if (!p.CanWrite || !p.CanRead) { continue; }

                MethodInfo mget = p.GetGetMethod(false);
                MethodInfo mset = p.GetSetMethod(false);

                // Get and set methods have to be public
                if (mget == null) { continue; }
                if (mset == null) { continue; }
                var queryValue = dashboardQuery.GetQueryValue(p.Name);
                if (queryValue.IsEmpty()) { continue; }
                p.SetValue(filter, queryValue);
            }

            return filter;
        }


        public static object ReplaceString(this object obj, FsDashboardQuery dashboardQuery)
        {
            try
            {
                if (obj.IsNull()) return null;
                if (dashboardQuery.ReplaceDictionary.IsNull()) return obj;
                if (obj is string)
                {
                    return obj.ToString().MultipleReplace(dashboardQuery.ReplaceDictionary);
                }
                return obj;
            }
            catch (Exception exp)
            {
                Logger.Warn("Replace Error".Add(
                    obj.ToString(),
                    exp.Message
                    ));
                return obj;
            }

            

        }


        

    }
}
