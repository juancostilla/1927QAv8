using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ems_app.Controllers
{
    public class RolePermissions
    {
        private const string ConnectionString = "NORCOConnectionString";
        
        // Role hierarchy (highest to lowest permission)
        private static readonly Dictionary<string, int> RoleHierarchy = new Dictionary<string, int>
        {
            {"Superuser", 6},
            {"Ambassador", 5},
            {"Initiator", 4},
            {"Articulation Officer", 3},
            {"Faculty", 2},
            {"Student Intake Aide", 1}
        };

        public static List<string> GetUserRoles(int userId)
        {
            var roles = new List<string>();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings[ConnectionString].ConnectionString))
            {
                var cmd = new SqlCommand(@"
                    SELECT DISTINCT r.RoleName 
                    FROM ROLES_USER ru 
                    JOIN ROLES r ON ru.RoleID = r.RoleID 
                    WHERE ru.UserID = @UserID
                    UNION
                    SELECT r.RoleName 
                    FROM TBLUSERS u 
                    JOIN ROLES r ON u.RoleID = r.RoleID 
                    WHERE u.UserID = @UserID", connection);
                cmd.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(reader.GetString(0));
                    }
                }
            }
            return roles;
        }

        public static string GetHighestRole(List<string> userRoles)
        {
            return userRoles
                .Where(role => RoleHierarchy.ContainsKey(role))
                .OrderByDescending(role => RoleHierarchy[role])
                .FirstOrDefault() ?? "Faculty";
        }

        public static string GetContextualActiveRole(List<string> userRoles, string currentPage = null)
        {
            if (currentPage == null)
                currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";

            // Context-specific role determination
            if (currentPage.Contains("Articulation") || currentPage.Contains("articulation"))
            {
                if (HasRole(userRoles, "Initiator")) return "Initiator";
                if (HasRole(userRoles, "Faculty")) return "Faculty";
                if (HasRole(userRoles, "Articulation Officer")) return "Articulation Officer";
                if (HasRole(userRoles, "Ambassador")) return "Ambassador";
            }
            else if (currentPage.Contains("Ambassador") || currentPage.Contains("ambassador"))
            {
                if (HasRole(userRoles, "Ambassador")) return "Ambassador";
            }
            else if (currentPage.Contains("Student") || currentPage.Contains("student"))
            {
                if (HasRole(userRoles, "Student Intake Aide")) return "Student Intake Aide";
                if (HasRole(userRoles, "Ambassador")) return "Ambassador";
                if (HasRole(userRoles, "Initiator")) return "Initiator";
            }

            // Default to highest role
            return GetHighestRole(userRoles);
        }

        public static int GetActiveRoleId(List<string> userRoles, int userId, int collegeId)
        {
            var activeRole = GetContextualActiveRole(userRoles);
            return GetRoleIdByName(activeRole, userId, collegeId);
        }

        public static int GetRoleIdByName(string roleName, int userId, int collegeId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings[ConnectionString].ConnectionString))
            {
                var cmd = new SqlCommand(@"
                    SELECT TOP 1 r.RoleID 
                    FROM ROLES r 
                    LEFT JOIN ROLES_USER ru ON r.RoleID = ru.RoleID 
                    LEFT JOIN TBLUSERS u ON r.RoleID = u.RoleID 
                    WHERE r.RoleName = @RoleName 
                    AND r.CollegeID = @CollegeID 
                    AND (ru.UserID = @UserID OR u.UserID = @UserID)", connection);
                
                cmd.Parameters.AddWithValue("@RoleName", roleName);
                cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                cmd.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        public static bool HasRole(List<string> userRoles, string requiredRole)
        {
            return userRoles.Contains(requiredRole);
        }

        public static bool CanCreateArticulation(int userId)
        {
            var userRoles = GetUserRoles(userId);
            return HasRole(userRoles, "Initiator") || HasRole(userRoles, "Superuser");
        }

        public static bool CanApproveInStage(List<string> userRoles, string stageRole)
        {
            return HasRole(userRoles, stageRole);
        }

        public static string GetDefaultStageFilter(List<string> userRoles)
        {
            var highestRole = GetHighestRole(userRoles);
            return highestRole == "Ambassador" ? "All" : highestRole;
        }

        public static bool CanDelete(List<string> userRoles)
        {
            return HasRole(userRoles, "Initiator") || 
                   HasRole(userRoles, "Ambassador") || 
                   HasRole(userRoles, "Superuser");
        }

        public static bool IsPageReadOnly(List<string> userRoles)
        {
            // Read-only if user only has AO and/or Faculty roles
            var editRoles = new[] { "Superuser", "Ambassador", "Initiator" };
            return !userRoles.Any(role => editRoles.Contains(role));
        }

        public static bool CanAccessAmbassadorModule(List<string> userRoles)
        {
            return HasRole(userRoles, "Ambassador") || HasRole(userRoles, "Superuser");
        }

        public static bool CanAccessStudentIntake(List<string> userRoles)
        {
            return HasRole(userRoles, "Ambassador") || 
                   HasRole(userRoles, "Initiator") || 
                   HasRole(userRoles, "Student Intake Aide") ||
                   HasRole(userRoles, "Superuser");
        }

        public static bool CanSeeErrorTracking(List<string> userRoles)
        {
            return HasRole(userRoles, "Superuser") || HasRole(userRoles, "Ambassador");
        }

        public static Dictionary<string, bool> GetErrorTrackingTabVisibility(List<string> userRoles)
        {
            return new Dictionary<string, bool>
            {
                {"AdminTab", HasRole(userRoles, "Superuser")},
                {"AmbassadorTab", HasRole(userRoles, "Ambassador") || HasRole(userRoles, "Superuser")},
                {"GeneralTab", HasRole(userRoles, "Ambassador") || HasRole(userRoles, "Superuser")}
            };
        }

        public static bool ShowApprovalButtons(List<string> userRoles, string selectedStage, bool showMyQueue)
        {
            // Don't show if "All" selected or queue unchecked
            if (selectedStage == "All" || !showMyQueue)
                return false;
                
            // Show if user has the selected stage role
            return HasRole(userRoles, selectedStage);
        }

        public static bool CanEditExhibit(List<string> userRoles)
        {
            return HasRole(userRoles, "Ambassador") || 
                   HasRole(userRoles, "Initiator") || 
                   HasRole(userRoles, "Superuser");
        }

        public static bool CanViewExhibit(List<string> userRoles)
        {
            // All roles can view exhibits, but edit permissions vary
            return userRoles.Count > 0;
        }

        public static bool CanViewMenuItems(List<string> userRoles, string menuRole)
        {
            return HasRole(userRoles, menuRole) || HasRole(userRoles, "Superuser");
        }

        public static List<string> GetVisibleMenuItems(List<string> userRoles)
        {
            var menuItems = new List<string>();
            
            if (HasRole(userRoles, "Initiator") || HasRole(userRoles, "Superuser"))
                menuItems.Add("Articulation");
                
            if (HasRole(userRoles, "Faculty") || HasRole(userRoles, "Superuser"))
                menuItems.Add("Faculty Review");
                
            if (HasRole(userRoles, "Articulation Officer") || HasRole(userRoles, "Superuser"))
                menuItems.Add("AO Review");
                
            if (HasRole(userRoles, "Ambassador") || HasRole(userRoles, "Superuser"))
            {
                menuItems.Add("Ambassador");
                menuItems.Add("User Management");
                menuItems.Add("Implementation");
            }
                
            if (HasRole(userRoles, "Student Intake Aide") || HasRole(userRoles, "Ambassador") || HasRole(userRoles, "Initiator") || HasRole(userRoles, "Superuser"))
                menuItems.Add("Student Intake");
                
            if (HasRole(userRoles, "Superuser") || HasRole(userRoles, "Ambassador"))
                menuItems.Add("Error Tracking");
                
            return menuItems;
        }

        public static string GetRoleGrantingPermission(List<string> userRoles, string action)
        {
            // Determine which role granted a specific permission for logging
            switch (action.ToLower())
            {
                case "create":
                case "submit":
                    // For articulation creation, always log as Initiator if user has that role
                    if (HasRole(userRoles, "Initiator")) return "Initiator";
                    if (HasRole(userRoles, "Superuser")) return "Superuser";
                    if (HasRole(userRoles, "Ambassador")) return "Ambassador";
                    break;
                case "approve":
                case "deny":
                    if (HasRole(userRoles, "Superuser")) return "Superuser";
                    if (HasRole(userRoles, "Ambassador")) return "Ambassador";
                    if (HasRole(userRoles, "Articulation Officer")) return "Articulation Officer";
                    if (HasRole(userRoles, "Faculty")) return "Faculty";
                    break;
                case "delete":
                    if (HasRole(userRoles, "Superuser")) return "Superuser";
                    if (HasRole(userRoles, "Ambassador")) return "Ambassador";
                    if (HasRole(userRoles, "Initiator")) return "Initiator";
                    break;
                case "edit":
                case "view":
                    return GetHighestRole(userRoles);
                case "access_ambassador":
                    if (HasRole(userRoles, "Superuser")) return "Superuser";
                    if (HasRole(userRoles, "Ambassador")) return "Ambassador";
                    break;
                case "access_student_intake":
                    if (HasRole(userRoles, "Superuser")) return "Superuser";
                    if (HasRole(userRoles, "Ambassador")) return "Ambassador";
                    if (HasRole(userRoles, "Initiator")) return "Initiator";
                    if (HasRole(userRoles, "Student Intake Aide")) return "Student Intake Aide";
                    break;
            }
            
            return GetHighestRole(userRoles);
        }

        public static void LogActionWithRole(int userId, string action, string details = "")
        {
            var userRoles = GetUserRoles(userId);
            var grantingRole = GetRoleGrantingPermission(userRoles, action);
            
            // Log to audit trail with role attribution
            var logMessage = $"{action} action taken by user {userId} via {grantingRole} role";
            if (!string.IsNullOrEmpty(details))
                logMessage += $": {details}";
                
            // Store in session for immediate access
            HttpContext.Current.Session["LastActionRole"] = grantingRole;
            
            // TODO: Implement actual audit logging to database
            System.Diagnostics.Debug.WriteLine($"AUDIT: {logMessage}");
        }

        public static void UpdateSessionWithUnionRoles(int userId, int collegeId)
        {
            var userRoles = GetUserRoles(userId);
            var activeRole = GetContextualActiveRole(userRoles);
            var activeRoleId = GetActiveRoleId(userRoles, userId, collegeId);

            // Update session variables for backward compatibility
            HttpContext.Current.Session["UserRoles"] = userRoles;
            HttpContext.Current.Session["RoleName"] = activeRole;
            HttpContext.Current.Session["RoleID"] = activeRoleId;
            HttpContext.Current.Session["rcRoleID"] = activeRoleId;
            HttpContext.Current.Session["HighestRole"] = GetHighestRole(userRoles);
            HttpContext.Current.Session["VisibleMenuItems"] = GetVisibleMenuItems(userRoles);
        }

        public static bool HasAnyRole(List<string> userRoles, params string[] requiredRoles)
        {
            return requiredRoles.Any(role => HasRole(userRoles, role));
        }

        public static bool HasAllRoles(List<string> userRoles, params string[] requiredRoles)
        {
            return requiredRoles.All(role => HasRole(userRoles, role));
        }
    }
}
