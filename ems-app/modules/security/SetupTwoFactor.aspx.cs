using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.Security;
using ems_app.Common.infrastructure;
using Google.Authenticator;
using ems_app.Controllers;
using System.Data.SqlClient;
using System.Linq;
using QRCoder;
using System.Drawing;
using System.IO;

namespace ems_app.modules.users
{
    public partial class SetupTwoFactor : System.Web.UI.Page
    {

        NORCODataContext norco_db = new NORCODataContext();
        protected string SecretKey { get; set; }
        protected string QrCodeUrl { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserName"] == null)
                {
                    Response.Redirect("~/modules/security/Login.aspx");
                    return;
                }
            }
        }

        protected void rblAutProvider_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblAutProvider.SelectedValue == "1")
            {
                Response.Redirect("~/modules/security/Authenticator.aspx");
            }
            else if (rblAutProvider.SelectedValue == "2")
            {
                Response.Redirect("~/modules/security/MSAuthenticator.aspx");
            }
        }
    }
}