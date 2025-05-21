using System;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using ems_app.Controllers;

namespace ems_app.UserControls.UI
{
    public class RoleDisplayManager
    {
        public class RoleDisplayInfo
        {
            public string ActiveRole { get; set; }
            public string AllRoles { get; set; }
            public bool IsAdministrator { get; set; }
            public bool ReviewArticulations { get; set; }
            public bool IsArticulationOfficer { get; set; }
            public bool SendArticulations { get; set; }
            public bool VRCStaff { get; set; }
        }

        public static RoleDisplayInfo GetUserRoleDisplay(int userId)
        {
            var userRoles = UserRoles.GetUserRolesWithPermissions(userId);
            var currentPage = HttpContext.Current.Request.Url.AbsolutePath;
            var activeRole = UserRoles.GetMostPermissiveRole(userId, currentPage);
            var combinedPermissions = UserRoles.GetCombinedPermissions(userId);

            return new RoleDisplayInfo
            {
                ActiveRole = activeRole,
                AllRoles = string.Join(", ", userRoles.Select(r => r.RoleName)),
                IsAdministrator = combinedPermissions.IsAdministrator,
                ReviewArticulations = combinedPermissions.ReviewArticulations,
                IsArticulationOfficer = combinedPermissions.IsArticulationOfficer,
                SendArticulations = combinedPermissions.SendArticulations,
                VRCStaff = combinedPermissions.VRCStaff
            };
        }

        public static void UpdateSessionWithCombinedPermissions(HttpSessionState session, RoleDisplayInfo roleInfo)
        {
            session["IsAdministrator"] = roleInfo.IsAdministrator;
            session["ReviewArticulations"] = roleInfo.ReviewArticulations;
            session["IsArticulationOfficer"] = roleInfo.IsArticulationOfficer;
            session["SendArticulations"] = roleInfo.SendArticulations;
            session["VRCStaff"] = roleInfo.VRCStaff;
            session["RoleName"] = roleInfo.ActiveRole;
        }
    }
}
