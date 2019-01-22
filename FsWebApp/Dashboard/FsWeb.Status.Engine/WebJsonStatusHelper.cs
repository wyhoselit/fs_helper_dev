using FsWeb.Status.Engine.DataItemDescriptions;

namespace FsWeb.Status.Engine
{
    public class WebJsonStatusHelper
    {
        public static FolderItemDescription BrowseFolder()
        {
            var rootFolder = new FolderItemDescription("Foreshow Json Helper", true);


            rootFolder.AddChild(JsonFsFormatView());

            rootFolder.AddChild(JsonPathView());

            return rootFolder;
        }

        public static FolderItemDescription JsonFsFormatView()
        {
            var path = "/xxx.json";
            //TopNPerfAnalysisView
            var view = new FolderItemDescription(
                "@@format", true);

            view.Properties.Add(
                new PropertyDescription(
                    "Sample",
                    "Sample",
                    path,
                    "Sample")
                );
            return view;
        }

        public static FolderItemDescription JsonPathView()
        {
            var path = "/xxx.json";
            //TopNPerfAnalysisView
            var view = new FolderItemDescription(
                "JsonPathformat", true);
            //https://www.newtonsoft.com/json/help/html/QueryJsonSelectToken.htm
            //https://www.newtonsoft.com/json/help/html/QueryJsonSelectTokenJsonPath.htm
            view.Properties.Add(
                new JsonPropertyDescription(
                    "Sample",
                    "Sample",
                    path,
                    "##Jsonpath")
                );
            return view;
        }
    }
}