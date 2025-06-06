using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System;

namespace ems_app.modules.cpl
{
    public partial class ExhibitFrame : System.Web.UI.Page
    {
        public string Map3Url
        { 
            get
            {
                return $"{Setting.GetMap3Url()}/exhibits?session={Session["EncryptedSessionID"]}";
            }
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            
        }

        
    }
}