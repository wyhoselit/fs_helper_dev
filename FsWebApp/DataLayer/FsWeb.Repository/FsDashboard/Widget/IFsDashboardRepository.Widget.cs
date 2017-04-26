using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model.ViewModel;
using FsDashboard.Model.Widget;

namespace FsWeb.Repository
{
    public partial interface IFsDashboardRepository
    {
        TopNWidgetAnalysisView GetFsDashboardWidget(string widgetName);
        TopNWidgetAnalysisView GetFsDashboardWidget(int widgetId);
        TopNWidgetAnalysisView GetFsDashboardWidget(Widget widget);
    }
}
