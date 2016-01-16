namespace FsWeb.WebApp.Modules.sbsamples
{
    using Nancy;

    public class sbSampleModule :NancyModule
    {
        public sbSampleModule()
            : base("/sbsamples")
        {
            this.Get["/"] = _ =>
                { return this.View["index"]; };

            this.Get["/forms"] = _ =>
            { return this.View["Forms"]; };

        }
    }
}
