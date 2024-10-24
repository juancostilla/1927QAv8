using System;
using System.Collections.Generic;
using System.Web.UI;
namespace ems_app.modules.users
{
    public partial class SetupTwoFactor : System.Web.UI.Page
    {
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
            Response.Redirect($"~/modules/security/Authenticator.aspx?app={rblAutProvider.SelectedValue}");
        }
    }
}