using Nancy;

namespace FsWeb.WebApp.Elk.Modules.AdminLTE2
{
    public class AdminLTE2Module : NancyModule
    {
        public AdminLTE2Module()
            : base("/AdminLTE2")
        {
            this.Get["/"] = _ =>
                { return this.View["Index"]; };

            this.Get["/Form/general"] = _ =>
            { return this.View["Form/General"]; };

            this.Get["/Form/Editors"] = _ =>
            { return this.View["Form/Editors"]; };

            this.Get["/Form/Advanced"] = _ =>
            { return this.View["Form/Advanced"]; };

            this.Get["/Tables/Simple"] = _ =>
                { return this.View["Tables/Simple"]; };

            this.Get["/Tables/Data"] = _ =>
            { return this.View["Tables/Data"]; };

            this.Get["/charts/chartjs"] = _ =>
                { return this.View["charts/chartjs"]; };

            this.Get["/charts/flot"] = _ =>
            { return this.View["charts/flot"]; };

            this.Get["/charts/inline"] = _ =>
            { return this.View["charts/inline"]; };

            this.Get["/Widgets"] = _ =>
            { return this.View["Widgets"]; };


            this.Get["/UI/General"] = _ =>
            { return this.View["UI/General"]; };
            this.Get["/UI/Icons"] = _ =>
            { return this.View["UI/Icons"]; };
            this.Get["/UI/Buttons"] = _ =>
            { return this.View["UI/Buttons"]; };
            this.Get["/UI/Sliders"] = _ =>
            { return this.View["UI/Silders"]; };
            this.Get["/UI/Timeline"] = _ =>
            { return this.View["UI/Timeline"]; };
            this.Get["/UI/Modals"] = _ =>
            { return this.View["UI/Modals"]; };


            this.Get["/Examples/Register"] = _ =>
            { return this.View["Examples/Register"]; };
        }
    }
}
