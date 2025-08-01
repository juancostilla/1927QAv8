using ems_app.Common; // Ensure this namespace contains RoleAccessControl
using ems_app.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.UserControls
{
    public partial class ChangeAmbassadorRole : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Ensure RoleAccessControl is accessible
                ems_app.Common.RoleAccessControl.UpdateSessionRoles();

                var userRoles = Session["UserRoles"] as List<string>;
                if (userRoles != null && Controllers.RolePermissions.HasRole(userRoles, "Initiator"))
                {
                    // User has Initiator role - they should not see this control at all
                    // Hide the entire control or redirect them away
                    this.Visible = false;
                    return;
                }
                else if (Role.InitiatorRoleIsAvailable(Session["UserID"].ToString()) == 1)
                {
                    // User does not have Initiator role but it is available, show switch role option
                    var roleData = Role.GetInitiatorRole(Session["UserID"].ToString());
                    lblMessage.InnerText = $"Articulations can only be made from the {roleData.RoleName.ToString()} role. Would you like to switch roles?";
                    btnConfirm.Visible = true;
                }
                else
                {
                    lblMessage.InnerText = "You are not authorized to make articulations.";
                    btnConfirm.Visible = false;
                }
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            var roleData = Role.GetInitiatorRoleData(Convert.ToInt32(Session["CollegeID"]));
            Session["RoleName"] = roleData.RoleName.ToString();
            Session["RoleID"] = roleData.RolelID.ToString();
            Session["rcRoleID"] = roleData.RolelID.ToString();

            // Ensure RoleAccessControl is accessible
            ems_app.Common.RoleAccessControl.UpdateSessionRoles();

            string changeRole = $"parent.document.getElementById('lblUserName').innerText = '{Session["FirstName"]} {Session["LastName"]} - {Session["RoleName"]}';";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "updateLabel", changeRole, true);
        }
    }
}

namespace ems_app.Common
{
    public static class RoleAccessControl
    {
        public static void UpdateSessionRoles()
        {
            // Implementation for updating session roles
            // Ensure this method updates the session roles as required
        }
    }
}