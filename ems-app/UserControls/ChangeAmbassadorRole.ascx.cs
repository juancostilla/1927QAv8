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
                
                // Check if user already has permission to create articulations through their current roles
                if (userRoles != null && Controllers.RolePermissions.CanCreateArticulation(Convert.ToInt32(Session["UserID"])))
                {
                    // User already has articulation creation permissions (Initiator or Superuser)
                    // They should not see this control at all
                    this.Visible = false;
                    return;
                }
                else if (Role.InitiatorRoleIsAvailable(Session["UserID"].ToString()) == 1)
                {
                    // User does not currently have articulation permissions but has access to a role that does
                    var roleData = Role.GetInitiatorRole(Session["UserID"].ToString());
                    
                    // Check what specific role they can switch to
                    if (Controllers.RolePermissions.HasRole(userRoles, "Superuser"))
                    {
                        lblMessage.InnerText = "Articulations can be created with your Superuser role. Would you like to activate it?";
                    }
                    else
                    {
                        lblMessage.InnerText = $"Articulations can only be made from the {roleData.RoleName.ToString()} role. Would you like to switch roles?";
                    }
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
            var userRoles = Session["UserRoles"] as List<string>;
            
            // Handle role switching based on what roles the user has
            if (Controllers.RolePermissions.HasRole(userRoles, "Superuser"))
            {
                // User has Superuser role, activate it
                Session["RoleName"] = "Superuser";
                // Get the Superuser role ID for this college
                var superuserRoleId = Controllers.RolePermissions.GetRoleIdByName("Superuser", Convert.ToInt32(Session["UserID"]), Convert.ToInt32(Session["CollegeID"]));
                Session["RoleID"] = superuserRoleId.ToString();
                Session["rcRoleID"] = superuserRoleId.ToString();
            }
            else
            {
                // Default to Initiator role switching
                var roleData = Role.GetInitiatorRoleData(Convert.ToInt32(Session["CollegeID"]));
                Session["RoleName"] = roleData.RoleName.ToString();
                Session["RoleID"] = roleData.RolelID.ToString();
                Session["rcRoleID"] = roleData.RolelID.ToString();
            }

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