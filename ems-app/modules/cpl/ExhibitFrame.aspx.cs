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
                string encryptedSessionID = Session["EncryptedSessionID"].ToString();
                string encodedToken = Uri.EscapeDataString(encryptedSessionID); // <- %2B, %3D, etc.
                return $"{Setting.GetMap3Url()}/exhibits?session={encodedToken}";
            }
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void linkTopLogout_Click(object sender, EventArgs e)
        {
            SessionManager.SignOutAndGoToLoginPage();
        }
    }
}