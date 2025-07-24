using System;
using System.Collections.Generic;
using System.Web;
using ems_app.Controllers;

namespace ems_app.Common.infrastructure
{
    public static class MenuHelper
    {
        public static bool IsMenuItemVisible(string requiredRole)
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            return userRoles != null && RolePermissions.HasRole(userRoles, requiredRole);
        }

        public static bool IsMenuItemVisible(string[] requiredRoles)
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            if (userRoles == null) return false;

            foreach (var role in requiredRoles)
            {
                if (RolePermissions.HasRole(userRoles, role))
                    return true;
            }
            return false;
        }

        public static bool CanAccessAmbassadorModule()
        {
            return IsMenuItemVisible("Ambassador");
        }

        public static bool CanAccessStudentIntakeModule()
        {
            return IsMenuItemVisible(new[] { "Ambassador", "Initiator", "Student Intake Aide" });
        }

        public static bool CanAccessErrorTracking()
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            return userRoles != null && 
                   (RolePermissions.HasRole(userRoles, "Superuser") || 
                    RolePermissions.HasRole(userRoles, "Ambassador"));
        }

        public static bool ShowAllErrorTrackingTabs()
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            return userRoles != null && RolePermissions.HasRole(userRoles, "Superuser");
        }
    }
}
