using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using ems_app.Controllers;

namespace ems_app.Common
{
    /// <summary>
    /// Role Access Control implementing union-of-roles model.
    /// Users automatically receive combined permissions from all assigned roles.
    /// Manual role switching is deprecated except for superuser actions.
    /// </summary>
    public static class RoleAccessControl
    {
        public static void CheckAmbassadorAccess()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || !RolePermissions.CanAccessAmbassadorModule(userRoles))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static void CheckStudentIntakeAccess()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || !RolePermissions.CanAccessStudentIntake(userRoles))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static void CheckInitiatorAccess()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || !RolePermissions.HasRole(userRoles, "Initiator"))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }
        
        public static bool CanCreateArticulation()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return false;
            
            return RolePermissions.HasRole(userRoles, "Initiator") || RolePermissions.HasRole(userRoles, "Superuser");
        }

        public static void CheckFacultyAccess()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || !RolePermissions.HasRole(userRoles, "Faculty"))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static void CheckArticulationOfficerAccess()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || !RolePermissions.HasRole(userRoles, "Articulation Officer"))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static void CheckErrorTrackingAccess()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || !RolePermissions.CanSeeErrorTracking(userRoles))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static bool IsPageReadOnly()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return true;
            
            // Check if user is SuperUser first (backward compatibility)
            var isSuperUser = HttpContext.Current.Session["SuperUser"] != null && 
                             Convert.ToBoolean(HttpContext.Current.Session["SuperUser"]);
            
            if (isSuperUser || RolePermissions.HasRole(userRoles, "Superuser")) return false;
            
            return RolePermissions.IsPageReadOnly(userRoles);
        }

        public static bool CanEditExhibit()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return false;
            
            var isSuperUser = HttpContext.Current.Session["SuperUser"] != null && 
                             Convert.ToBoolean(HttpContext.Current.Session["SuperUser"]);
            
            return isSuperUser || RolePermissions.CanEditExhibit(userRoles);
        }

        public static bool CanDeleteArticulation()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return false;
            
            var isSuperUser = HttpContext.Current.Session["SuperUser"] != null && 
                             Convert.ToBoolean(HttpContext.Current.Session["SuperUser"]);
            
            return isSuperUser || RolePermissions.CanDelete(userRoles);
        }
        
        public static string GetRolesSummary()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || userRoles.Count == 0) return "No roles assigned";
            
            var activeRole = GetActiveRoleForDisplay();
            var allRoles = string.Join(", ", userRoles);
            
            return $"Active: {activeRole} | All: {allRoles}";
        }

        public static void SetPageReadOnly(System.Web.UI.Page page)
        {
            if (IsPageReadOnly())
            {
                SetControlsReadOnly(page);
            }
        }

        public static void UpdateSessionRoles()
        {
            var userId = HttpContext.Current.Session["UserID"];
            var collegeId = HttpContext.Current.Session["CollegeID"];
            
            if (userId != null && collegeId != null)
            {
                RolePermissions.UpdateSessionWithUnionRoles(
                    Convert.ToInt32(userId), 
                    Convert.ToInt32(collegeId)
                );
                
                // Update active role ID for current page context
                UpdateActiveRoleForCurrentPage();
                
                // Log the session update for audit purposes
                var userRoles = GetUserRolesFromSession();
                if (userRoles != null)
                {
                    var activeRoleId = HttpContext.Current.Session["ActiveRoleID"];
                    System.Diagnostics.Debug.WriteLine($"AUDIT: Session updated for user {userId} with roles: {string.Join(", ", userRoles)}, Active Role ID: {activeRoleId}");
                }
            }
        }
        
        /// <summary>
        /// Updates the active role ID based on current page context for accurate audit logging
        /// </summary>
        public static void UpdateActiveRoleForCurrentPage()
        {
            try
            {
                var userRoles = GetUserRolesFromSession();
                var userId = HttpContext.Current.Session["UserID"];
                var collegeId = HttpContext.Current.Session["CollegeID"];
                
                if (userRoles != null && userId != null && collegeId != null)
                {
                    var contextualRole = RolePermissions.GetContextualActiveRole(userRoles);
                    var contextualRoleId = RolePermissions.GetRoleIdByName(contextualRole, Convert.ToInt32(userId), Convert.ToInt32(collegeId));
                    
                    HttpContext.Current.Session["ActiveRoleID"] = contextualRoleId;
                    HttpContext.Current.Session["RoleName"] = contextualRole;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR updating active role for current page: {ex.Message}");
            }
        }

        public static string GetActiveRoleForDisplay()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || userRoles.Count == 0) return "No Role";
            
            // Return contextual role based on current page
            return RolePermissions.GetContextualActiveRole(userRoles);
        }

        public static string GetActiveRole()
        {
            // Add logic to retrieve the active role here
            return "DefaultRole"; // Replace with actual implementation
        }

        public static string GetRoleGrantingAction(string action)
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return "Unknown";
            
            return RolePermissions.GetRoleGrantingPermission(userRoles, action);
        }
        
        public static List<string> GetAllUserRoles()
        {
            return GetUserRolesFromSession() ?? new List<string>();
        }
        
        public static bool HasAnyRole(params string[] roles)
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return false;
            
            return RolePermissions.HasAnyRole(userRoles, roles);
        }
        
        public static bool HasAllRoles(params string[] roles)
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return false;
            
            return RolePermissions.HasAllRoles(userRoles, roles);
        }
        
        public static Dictionary<string, bool> GetMenuVisibility()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null) return new Dictionary<string, bool>();
            
            return new Dictionary<string, bool>
            {
                {"Articulation", RolePermissions.HasRole(userRoles, "Initiator") || RolePermissions.HasRole(userRoles, "Superuser")},
                {"Faculty", RolePermissions.HasRole(userRoles, "Faculty") || RolePermissions.HasRole(userRoles, "Superuser")},
                {"ArticulationOfficer", RolePermissions.HasRole(userRoles, "Articulation Officer") || RolePermissions.HasRole(userRoles, "Superuser")},
                {"Ambassador", RolePermissions.HasRole(userRoles, "Ambassador") || RolePermissions.HasRole(userRoles, "Superuser")},
                {"StudentIntake", RolePermissions.CanAccessStudentIntake(userRoles)},
                {"ErrorTracking", RolePermissions.CanSeeErrorTracking(userRoles)}
            };
        }

        private static List<string> GetUserRolesFromSession()
        {
            var userRoles = HttpContext.Current.Session["UserRoles"] as List<string>;
            
            // If UserRoles not in session, try to populate it
            if (userRoles == null)
            {
                var userId = HttpContext.Current.Session["UserID"];
                if (userId != null)
                {
                    userRoles = RolePermissions.GetUserRoles(Convert.ToInt32(userId));
                    HttpContext.Current.Session["UserRoles"] = userRoles;
                    
                    // Also update other session variables for consistency
                    var collegeId = HttpContext.Current.Session["CollegeID"];
                    if (collegeId != null)
                    {
                        RolePermissions.UpdateSessionWithUnionRoles(
                            Convert.ToInt32(userId), 
                            Convert.ToInt32(collegeId)
                        );
                    }
                }
            }
            
            return userRoles;
        }

        private static void SetControlsReadOnly(System.Web.UI.Control parent)
        {
            foreach (System.Web.UI.Control control in parent.Controls)
            {
                if (control is System.Web.UI.WebControls.TextBox textBox)
                    textBox.ReadOnly = true;
                else if (control is System.Web.UI.WebControls.DropDownList dropDown)
                    dropDown.Enabled = false;
                else if (control is System.Web.UI.WebControls.CheckBox checkBox)
                    checkBox.Enabled = false;
                else if (control is System.Web.UI.WebControls.Button button)
                    button.Enabled = false;
                else if (control is Telerik.Web.UI.RadButton radButton)
                    radButton.Enabled = false;
                else if (control is System.Web.UI.WebControls.LinkButton linkButton)
                    linkButton.Enabled = false;
                else if (control is Telerik.Web.UI.RadComboBox radCombo)
                    radCombo.Enabled = false;
                else if (control is Telerik.Web.UI.RadTextBox radTextBox)
                    radTextBox.ReadOnly = true;
                
                // Recursively check child controls
                if (control.HasControls())
                    SetControlsReadOnly(control);
            }
        }
        
        /// <summary>
        /// Logs an action with the role that granted the permission for audit purposes
        /// </summary>
        public static void LogActionWithRole(string action, string details = "")
        {
            var userId = HttpContext.Current.Session["UserID"];
            if (userId != null)
            {
                RolePermissions.LogActionWithRole(Convert.ToInt32(userId), action, details);
            }
        }
        
        /// <summary>
        /// Gets the current page context to determine appropriate role display
        /// </summary>
        public static string GetPageContext()
        {
            var currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";
            
            if (currentPage.Contains("Articulation") || currentPage.Contains("articulation"))
                return "Articulation";
            else if (currentPage.Contains("Ambassador") || currentPage.Contains("ambassador"))
                return "Ambassador";
            else if (currentPage.Contains("Student") || currentPage.Contains("student"))
                return "Student Intake";
            else if (currentPage.Contains("Faculty") || currentPage.Contains("faculty"))
                return "Faculty";
            else if (currentPage.Contains("Error") || currentPage.Contains("error"))
                return "Error Tracking";
            else
                return "General";
        }
    }
}
