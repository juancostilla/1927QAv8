using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System;

namespace ems_app.modules.cpl
{
    public partial class ExhibitFrame : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            litContent.Text = await NextJs.GetPage($"{Setting.Map3Url()}/exhibits");
        }
    }
}