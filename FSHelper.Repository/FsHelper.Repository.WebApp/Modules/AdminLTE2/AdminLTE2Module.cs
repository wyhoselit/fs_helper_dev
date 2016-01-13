using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Modules
{
    using Nancy;

    public class AdminLTE2Module : NancyModule
    {
        public AdminLTE2Module()
            : base("/AdminLTE2")
        {
            Get["/"] = _ =>
                { return View["Index"]; };

            Get["/Form/general"] = _ =>
            { return View["Form/General"]; };

            Get["/Form/Editors"] = _ =>
            { return View["Form/Editors"]; };

            Get["/Form/Advanced"] = _ =>
            { return View["Form/Advanced"]; };

            Get["/Tables/Simple"] = _ =>
                { return View["Tables/Simple"]; };

            Get["/Tables/Data"] = _ =>
            { return View["Tables/Data"]; };

            Get["/charts/chartjs"] = _ =>
                { return View["charts/chartjs"]; };

            Get["/charts/flot"] = _ =>
            { return View["charts/flot"]; };

            Get["/charts/inline"] = _ =>
            { return View["charts/inline"]; };

            Get["/Widgets"] = _ =>
            { return View["Widgets"]; };


            Get["/UI/General"] = _ =>
            { return View["UI/General"]; };
            Get["/UI/Icons"] = _ =>
            { return View["UI/Icons"]; };
            Get["/UI/Buttons"] = _ =>
            { return View["UI/Buttons"]; };
            Get["/UI/Sliders"] = _ =>
            { return View["UI/Silders"]; };
            Get["/UI/Timeline"] = _ =>
            { return View["UI/Timeline"]; };
            Get["/UI/Modals"] = _ =>
            { return View["UI/Modals"]; };


            Get["/Examples/Register"] = _ =>
            { return View["Examples/Register"]; };
        }
    }
}
