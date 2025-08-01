using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using ems_app.Common;
using ems_app.Controllers;

namespace ems_app.modules.dashboard
{
    public partial class UnionOfRolesDemo : Page
    {
        private List<string> _userRoles;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure union-of-roles session is updated
            Common.RoleAccessControl.UpdateSessionRoles();
            
            if (!IsPostBack)
            {
                LoadUserInformation();
                LoadAuditSample();
            }
        }

        private void LoadUserInformation()
        {
            _userRoles = Session["UserRoles"] as List<string> ?? new List<string>();
            
            lblUserId.Text = Session["UserID"]?.ToString() ?? "Unknown";
            lblAllRoles.Text = _userRoles.Count > 0 ? string.Join(", ", _userRoles) : "No roles assigned";
            lblActiveRole.Text = Common.RoleAccessControl.GetActiveRoleForDisplay();
            lblHighestRole.Text = RolePermissions.GetHighestRole(_userRoles);
            lblPageContext.Text = Common.RoleAccessControl.GetPageContext();
        }

        private void LoadAuditSample()
        {
            var sampleEntries = new List<string>
            {
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] User {Session["UserID"]} - view action taken via {RolePermissions.GetRoleGrantingPermission(_userRoles, "view")} role: Page accessed",
                $"[{DateTime.Now.AddMinutes(-5):yyyy-MM-dd HH:mm:ss}] User {Session["UserID"]} - approve action taken via {RolePermissions.GetRoleGrantingPermission(_userRoles, "approve")} role: Stage: Faculty",
                $"[{DateTime.Now.AddMinutes(-10):yyyy-MM-dd HH:mm:ss}] User {Session["UserID"]} - delete action taken via {RolePermissions.GetRoleGrantingPermission(_userRoles, "delete")} role: Articulation deletion"
            };
            
            lblAuditSample.Text = string.Join("<br/>", sampleEntries);
        }

        protected void btnTestAction_Click(object sender, EventArgs e)
        {
            // Log a test action for demonstration
            Common.RoleAccessControl.LogActionWithRole("test", "Demo button clicked");
            
            // Refresh audit sample
            LoadAuditSample();
            
            // Show feedback
            Response.Write("<script>alert('Test action logged! Check audit sample above.');</script>");
        }

        // Properties for permission checks (used in markup)
        public bool CanCreateArticulation => RolePermissions.HasRole(_userRoles ?? GetUserRoles(), "Initiator");
        public bool CanApprove => RolePermissions.HasRole(_userRoles ?? GetUserRoles(), "Faculty") || 
                                  RolePermissions.HasRole(_userRoles ?? GetUserRoles(), "Articulation Officer") ||
                                  RolePermissions.HasRole(_userRoles ?? GetUserRoles(), "Ambassador");
        public bool CanDelete => RolePermissions.CanDelete(_userRoles ?? GetUserRoles());
        public bool CanEditExhibit => RolePermissions.CanEditExhibit(_userRoles ?? GetUserRoles());
        public bool CanAccessAmbassador => RolePermissions.CanAccessAmbassadorModule(_userRoles ?? GetUserRoles());
        public bool CanAccessStudentIntake => RolePermissions.CanAccessStudentIntake(_userRoles ?? GetUserRoles());

        public string GetPermissionRole(string action)
        {
            var roles = _userRoles ?? GetUserRoles();
            return RolePermissions.GetRoleGrantingPermission(roles, action);
        }

        public Dictionary<string, bool> GetMenuVisibility()
        {
            return Common.RoleAccessControl.GetMenuVisibility();
        }

        private List<string> GetUserRoles()
        {
            if (_userRoles == null)
            {
                _userRoles = Session["UserRoles"] as List<string> ?? new List<string>();
            }
            return _userRoles;
        }
    }
}