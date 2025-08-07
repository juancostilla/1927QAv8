using System;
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
        
        /// <summary>
        /// CRITICAL FIX: Strict permission check for articulation creation
        /// This addresses the highlighted issue: "If a user does not have the initiator role, they should not have the option to create an articulation from any area of the site that allows it."
        /// </summary>
        public static bool CanCreateArticulation()
        {
            var userRoles = GetUserRolesFromSession();
            var userId = GetUserIdFromSession();
            
            // CRITICAL: Use strict permission checking
            if (userRoles == null || userId == 0) return false;
            
            // Only allow if user explicitly has Initiator or Superuser role
            bool hasInitiatorRole = RolePermissions.HasRole(userRoles, "Initiator");
            bool hasSuperuserRole = RolePermissions.HasRole(userRoles, "Superuser");
            
            // Log the permission check for debugging
            System.Diagnostics.Debug.WriteLine($"PERMISSION_CHECK: User {userId} - Initiator: {hasInitiatorRole}, Superuser: {hasSuperuserRole}, Roles: [{string.Join(", ", userRoles)}]");
            
            return hasInitiatorRole || hasSuperuserRole;
        }

        /// <summary>
        /// Helper method to get user ID from session
        /// </summary>
        private static int GetUserIdFromSession()
        {
            var userId = HttpContext.Current?.Session["UserID"];
            return userId != null ? Convert.ToInt32(userId) : 0;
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

        /// <summary>
        /// ISSUE RESOLUTION: Enhanced active role display for per-page context
        /// This supports the highlighted issue resolution for per-page role visibility
        /// </summary>
        public static string GetActiveRoleForDisplay()
        {
            var userRoles = GetUserRolesFromSession();
            if (userRoles == null || userRoles.Count == 0) return "No Role";
            
            // Use the most permissive role for current page instead of just contextual role
            var currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";
            return RolePermissions.GetMostPermissiveRoleForPage(userRoles, currentPage);
        }

        /// <summary>
        /// Gets detailed role information for the current page context
        /// </summary>
        public static PageRoleInfo GetPageRoleInfo()
        {
            var userRoles = GetUserRolesFromSession();
            var currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";
            
            if (userRoles == null || userRoles.Count == 0)
            {
                return new PageRoleInfo
                {
                    ActiveRole = "No Role",
                    PageType = "Unknown",
                    AllRoles = new List<string>(),
                    Permissions = new List<string>()
                };
            }

            var activeRole = RolePermissions.GetMostPermissiveRoleForPage(userRoles, currentPage);
            var pageType = GetPageTypeName(currentPage);
            var permissions = GetPagePermissions(userRoles, currentPage);

            return new PageRoleInfo
            {
                ActiveRole = activeRole,
                PageType = pageType,
                AllRoles = userRoles,
                Permissions = permissions,
                CurrentPage = currentPage
            };
        }

        /// <summary>
        /// Gets the page type name for display purposes
        /// </summary>
        private static string GetPageTypeName(string currentPage)
        {
            var page = currentPage.ToLower();
            if (page.Contains("articulation") || page.Contains("exhibit")) return "Articulation Management";
            if (page.Contains("ambassador")) return "Ambassador Module";
            if (page.Contains("student") || page.Contains("military")) return "Student Intake";
            if (page.Contains("error")) return "Error Tracking";
            if (page.Contains("profile") || page.Contains("security")) return "User Profile";
            if (page.Contains("dashboard") || page.Contains("default")) return "Dashboard";
            return "General";
        }

        /// <summary>
        /// Gets permissions available to the user on the current page
        /// </summary>
        private static List<string> GetPagePermissions(List<string> userRoles, string currentPage)
        {
            var permissions = new List<string>();
            
            // Check various permissions based on page context
            if (RolePermissions.CanCreateArticulation(Convert.ToInt32(HttpContext.Current.Session["UserID"] ?? "0")))
                permissions.Add("Create Articulations");
                
            if (RolePermissions.CanDelete(userRoles))
                permissions.Add("Delete");
                
            if (RolePermissions.CanEditExhibit(userRoles))
                permissions.Add("Edit");
                
            if (RolePermissions.CanAccessAmbassadorModule(userRoles))
                permissions.Add("Ambassador Access");
                
            if (RolePermissions.CanAccessStudentIntake(userRoles))
                permissions.Add("Student Intake");
                
            if (RolePermissions.CanSeeErrorTracking(userRoles))
                permissions.Add("Error Tracking");
                
            return permissions;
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

    /// <summary>
    /// Information about the user's role context for the current page
    /// </summary>
    public class PageRoleInfo
    {
        public string ActiveRole { get; set; }
        public string PageType { get; set; }
        public List<string> AllRoles { get; set; } = new List<string>();
        public List<string> Permissions { get; set; } = new List<string>();
        public string CurrentPage { get; set; }
    }
}
