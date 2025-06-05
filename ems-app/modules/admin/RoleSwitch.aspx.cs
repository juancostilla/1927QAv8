using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app;
using ems_app.Services;

namespace ems_app.modules.admin
{
    public partial class RoleSwitch : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SuperUser"] == null || !(bool)Session["SuperUser"])
                {
                    Response.Redirect("~/modules/security/NoAccess.aspx");
                    return;
                }

                // Disable role switching UI unconditionally for union-of-roles model
                lblMessage.Text = "Role switching is currently disabled.";
                btnSwitchRole.Enabled = false;
                ddlRoles.Enabled = false;
                txtUserID.Enabled = false;
                return;

                // LoadRoles(); // Disabled since role switching is retired
            }
        }

        private void LoadRoles()
        {
            var roles = GlobalUtil.GetAllRoles(); // Implement this method to get all roles
            ddlRoles.DataSource = roles;
            ddlRoles.DataTextField = "RoleName";
            ddlRoles.DataValueField = "RoleID";
            ddlRoles.DataBind();
        }

        protected void btnSwitchRole_Click(object sender, EventArgs e)
        {
            // Role switching is disabled for normal users; no action taken
            lblMessage.Text = "Role switching is disabled.";
        }
    }
}
