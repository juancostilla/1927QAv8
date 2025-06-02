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

                LoadRoles();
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
            int userId;
            int roleId;

            if (!int.TryParse(txtUserID.Text.Trim(), out userId))
            {
                lblMessage.Text = "Invalid User ID.";
                return;
            }

            if (!int.TryParse(ddlRoles.SelectedValue, out roleId))
            {
                lblMessage.Text = "Invalid Role selection.";
                return;
            }

            // Perform role switch logic - e.g., update session or impersonation context
            // This is a placeholder - implement as per your application's requirements

            // Update session with new role
            Session["UserID"] = userId;
            Session["CurrentRoleID"] = roleId;

            // Invalidate permission cache for user
            PermissionService.InvalidateCache(userId);

            lblMessage.Text = $"User {userId} is now impersonating role {ddlRoles.SelectedItem.Text}.";
        }
    }
}
