using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Status.Engine.DataItemDescriptions;
using Status.StatusServer.Common.Classes;

namespace FsWeb.Status.Engine
{
    public class WebAppStatusHelper
    {
        public static FolderItemDescription BrowseFolder()
        {
            var rootFolder = new FolderItemDescription("Foreshow WebApi", true);

            //Performance

            var perfItems = new FolderItemDescription("Performance", true);
            rootFolder.AddChild(perfItems);

            perfItems.AddChild(TopNPerfAnalysisView());

            var stateItems = new FolderItemDescription("Health State", true);
            rootFolder.AddChild(stateItems);
            stateItems.AddChild(TopNHealthStateAnalysisView());

            return rootFolder;
        }

        public static FolderItemDescription TopNPerfAnalysisView()
        {
            var path = "/sdata/performance/topNAnalysisView.json?";
            //TopNPerfAnalysisView
            var topNAnalysisView = new FolderItemDescription(
                "TopN AnalysisView", true);

            var topNAnalysis = new TopNPerfAnalysisView();


            foreach (var propName in topNAnalysis
                .GetProperties()
                .Select(s => s.Name)
                .OrderBy(o => o))
            {
                if (propName.Match("AlertSummary")) continue;
                if (propName.Match("apiRequestConfig")) continue;
                if (propName.Match("^analysisValue$")) continue;
                if (propName.Match("alertSummary")) continue;
                if (propName.Match("alertAnalysisView")) continue;
                if (propName.Match("healthStateView")) continue;
                if (propName.Match("analysisValueColor")) continue;

                topNAnalysisView.Properties.Add(
                    new PropertyDescription(
                        propName,
                        propName,
                        path,
                        propName)
                    );
            }


            //alertSummary
            //topNPerfAnalysisView.Properties.Add(
            //    new PropertyDescription(
            //        "AlertSummary",
            //        "Alert Summary",
            //        path,
            //        topNPerfAnalysis.AlertSummary.GetProperties().
            //            Select(s => s.Name)
            //            .OrderBy(o => o)
            //            .ToArray()
            //        , CommonDataType.Double)
            //    );
            //AnalysisValue

            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "AnalysisValue",
                    "Analysis Value",
                    path,
                    topNAnalysis.AnalysisValue.GetProperties().
                        Select(s => s.Name).ToArray(),
                    CommonDataType.Double)
                );

            //healthStateSummary
            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "healthStateSummary",
                    "HealthState Summary",
                    path,
                    topNAnalysis.HealthStateSummary.GetProperties().
                        Select(s => s.Name)
                        .OrderBy(o => o)
                        .ToArray()
                    , CommonDataType.Double)
                );
            //analysisValueColor
            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "AnalysisValueColor",
                    "Analysis Value Color",
                    path,
                    topNAnalysis.AnalysisValueColor.GetProperties().
                        Select(s => s.Name).ToArray())
                );
            //apiRequestConfig
            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "ApiRequestConfig",
                    "Api Request Config",
                    path,
                    topNAnalysis.ApiRequestConfig.GetProperties()
                        .Where(w => w.Name.Match("Color$"))
                        .Select(s => s.Name).ToArray())
                );
            return topNAnalysisView;
        }

        public static FolderItemDescription TopNHealthStateAnalysisView()
        {
            var path = "/sdata/healthstate/topNAnalysisView.json?";
            //TopNPerfAnalysisView
            var topNAnalysisView = new FolderItemDescription(
                "TopN AnalysisView", true);

            var topNAnalysis = new TopNHealthStateAnalysisView();


            foreach (var propName in topNAnalysis
                .GetProperties()
                .Select(s => s.Name)
                .OrderBy(o => o))
            {
                if (propName.Match("AlertSummary")) continue;
                if (propName.Match("apiRequestConfig")) continue;
                if (propName.Match("^analysisValue$")) continue;
                if (propName.Match("alertSummary")) continue;
                if (propName.Match("alertAnalysisView")) continue;
                if (propName.Match("performanceView")) continue;
                if (propName.Match("analysisValueColor")) continue;

                topNAnalysisView.Properties.Add(
                    new PropertyDescription(
                        propName,
                        propName,
                        path,
                        propName)
                    );
            }
            //healthStateSummary
            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "healthStateSummary",
                    "HealthState Summary",
                    path,
                    topNAnalysis.HealthStateSummary.GetProperties().
                        Select(s => s.Name)
                        .OrderBy(o => o)
                        .ToArray()
                    , CommonDataType.Double)
                );

            //alertSummary
            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "AlertSummary",
                    "Alert Summary",
                    path,
                    topNAnalysis.AlertSummary.GetProperties().
                        Select(s => s.Name)
                        .OrderBy(o => o)
                        .ToArray()
                    , CommonDataType.Double)
                );
            //AnalysisValue

            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "AnalysisValue",
                    "Analysis Value",
                    path,
                    topNAnalysis.AnalysisValue.GetProperties().
                        Select(s => s.Name).ToArray(),
                    CommonDataType.Double)
                );
            //analysisValueColor
            //topNPerfAnalysisView.Properties.Add(
            //    new PropertyDescription(
            //        "AnalysisValueColor",
            //        "Analysis Value Color",
            //        path,
            //        topNAnalysis.AnalysisValueColor.GetProperties().
            //            Select(s => s.Name).ToArray())
            //    );
            //apiRequestConfig
            topNAnalysisView.Properties.Add(
                new PropertyDescription(
                    "ApiRequestConfig",
                    "Api Request Config",
                    path,
                    topNAnalysis.ApiRequestConfig.GetProperties()
                        .Where(w => w.Name.Match("Color$"))
                        .Select(s => s.Name).ToArray())
                );
            return topNAnalysisView;
        }
    }
}