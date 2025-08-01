using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using ems_app.Common;
using ems_app.Controllers;

namespace ems_app
{
    public partial class TestUnionOfRoles : Page
    {
        private List<string> _userRoles;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure union-of-roles session is updated
            Common.RoleAccessControl.UpdateSessionRoles();
            
            if (!IsPostBack)
            {
                LoadUserInformation();
            }
        }

        private void LoadUserInformation()
        {
            _userRoles = Session["UserRoles"] as List<string> ?? new List<string>();
            
            lblUserId.Text = Session["UserID"]?.ToString() ?? "Not Set";
            lblUserName.Text = Session["UserName"]?.ToString() ?? "Not Set";
            lblAllRoles.Text = _userRoles.Count > 0 ? string.Join(", ", _userRoles) : "No roles assigned";
            lblActiveRole.Text = Common.RoleAccessControl.GetActiveRoleForDisplay();
            lblHighestRole.Text = RolePermissions.GetHighestRole(_userRoles);
            lblPageContext.Text = Common.RoleAccessControl.GetPageContext();
            lblIsSuperUser.Text = (Session["SuperUser"]?.ToString() ?? "false");
            lblCollegeId.Text = Session["CollegeID"]?.ToString() ?? "Not Set";
        }

        // Properties for permission checks (used in markup)
        public bool CanCreateArticulation => RolePermissions.HasRole(GetUserRoles(), "Initiator") || RolePermissions.HasRole(GetUserRoles(), "Superuser");
        public bool CanAccessAmbassador => RolePermissions.CanAccessAmbassadorModule(GetUserRoles());
        public bool CanAccessStudentIntake => RolePermissions.CanAccessStudentIntake(GetUserRoles());
        public bool CanDelete => RolePermissions.CanDelete(GetUserRoles());

        public string GetPermissionRole(string action)
        {
            var roles = GetUserRoles();
            return RolePermissions.GetRoleGrantingPermission(roles, action);
        }

        private List<string> GetUserRoles()
        {
            if (_userRoles == null)
            {
                _userRoles = Session["UserRoles"] as List<string> ?? new List<string>();
            }
            return _userRoles;
        }

        protected void btnTestCreate_Click(object sender, EventArgs e)
        {
            Common.RoleAccessControl.LogActionWithRole("create", "Test articulation creation from test page");
            lblLastAction.Text = $"Create action logged with role: {GetPermissionRole("create")} at {DateTime.Now:HH:mm:ss}";
        }

        protected void btnTestApprove_Click(object sender, EventArgs e)
        {
            Common.RoleAccessControl.LogActionWithRole("approve", "Test approval action from test page");
            lblLastAction.Text = $"Approve action logged with role: {GetPermissionRole("approve")} at {DateTime.Now:HH:mm:ss}";
        }

        protected void btnTestDelete_Click(object sender, EventArgs e)
        {
            Common.RoleAccessControl.LogActionWithRole("delete", "Test deletion action from test page");
            lblLastAction.Text = $"Delete action logged with role: {GetPermissionRole("delete")} at {DateTime.Now:HH:mm:ss}";
        }

        protected void btnRefreshSession_Click(object sender, EventArgs e)
        {
            // Force refresh of union-of-roles session data
            Common.RoleAccessControl.UpdateSessionRoles();
            LoadUserInformation();
            lblLastAction.Text = $"Session refreshed at {DateTime.Now:HH:mm:ss}";
        }
    }
}