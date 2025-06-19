using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace ems_app.Common.infrastructure
{
    public static class ReadOnlyAccess
    {
        // List of menu IDs that should be read-only for Faculty and AO roles
        private static readonly int[] ReadOnlyMenuIds = new int[] { 65, 67, 34, 35 };

        // List of role names that should have read-only access to specific modules
        private static readonly string[] ReadOnlyRoles = new string[] { "Faculty", "Articulation Officer" };

        /// <summary>
        /// Checks if the current user role should have read-only access to the specified menu
        /// </summary>
        /// <param name="menuId">The menu ID to check</param>
        /// <param name="session">The current HttpSessionState to get role information</param>
        /// <returns>True if the user should have read-only access, false otherwise</returns>
        public static bool IsReadOnly(int menuId, HttpSessionState session)
        {
            if (session == null || session["RoleName"] == null)
                return false;

            string roleName = session["RoleName"].ToString();
            
            // Super users always have full access
            if (session["SuperUser"] != null && Convert.ToBoolean(session["SuperUser"]))
                return false;
                
            return ReadOnlyMenuIds.Contains(menuId) && ReadOnlyRoles.Contains(roleName);
        }
    }
}