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
        
        // Role conflict rules - roles that should not be assigned together
        private static readonly Dictionary<string, string[]> RoleConflicts = new Dictionary<string, string[]>
        {
            {"Initiator", new[] {"Student Intake Aide"}}, // Initiator includes Student Intake permissions
            {"Ambassador", new[] {"Initiator", "Faculty", "Articulation Officer", "Student Intake Aide"}}, // Ambassador includes all permissions
            {"Superuser", new[] {"Ambassador", "Initiator", "Faculty", "Articulation Officer", "Student Intake Aide"}} // Superuser includes all permissions
        };
        
        // Future-ready: Infrastructure for special role switching scenarios
        public static bool IsSpecialRoleSwitchingEnabled(List<string> userRoles)
        {
            // Reserved for future impersonation or high-security approval features
            // Currently returns false as no explicit switching is needed
            return false;
        }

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

        // Page-specific role priorities (most permissive first)
        private static readonly Dictionary<string, string[]> PageRolePriorities = new Dictionary<string, string[]>
        {
            {"articulation", new[] {"Initiator", "Ambassador", "Articulation Officer", "Faculty"}},
            {"ambassador", new[] {"Ambassador", "Initiator"}},
            {"student", new[] {"Ambassador", "Initiator", "Student Intake Aide"}},
            {"exhibit", new[] {"Initiator", "Ambassador", "Faculty", "Articulation Officer"}},
            {"error", new[] {"Ambassador", "Superuser"}},
            {"default", new[] {"Ambassador", "Initiator", "Articulation Officer", "Faculty", "Student Intake Aide"}}
        };

        public static string GetContextualActiveRole(List<string> userRoles, string currentPage = null)
        {
            if (currentPage == null)
                currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";

            var pageType = GetPageType(currentPage);
            var priorities = PageRolePriorities.ContainsKey(pageType) ? PageRolePriorities[pageType] : PageRolePriorities["default"];
            
            // Return first role from priority list that user has
            foreach (var role in priorities)
            {
                if (HasRole(userRoles, role))
                    return role;
            }

            return GetHighestRole(userRoles);
        }

        private static string GetPageType(string currentPage)
        {
            var page = currentPage.ToLower();
            if (page.Contains("articulation") || page.Contains("exhibit")) return "articulation";
            if (page.Contains("ambassador")) return "ambassador";
            if (page.Contains("student") || page.Contains("military")) return "student";
            if (page.Contains("error")) return "error";
            return "default";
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

        public static string GetRoleGrantingPermission(List<string> userRoles, string action, string currentPage = null)
        {
            // Get contextual active role for current page
            var contextualRole = GetContextualActiveRole(userRoles, currentPage);
            
            // Action-specific role determination with context awareness
            switch (action.ToLower())
            {
                case "create":
                case "submit":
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
                    return contextualRole; // Use contextual role for view/edit actions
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
            
            return contextualRole;
        }

        public static void LogActionWithRole(int userId, string action, string details = "")
        {
            var userRoles = GetUserRoles(userId);
            var currentPage = HttpContext.Current?.Request.Url.AbsolutePath;
            var grantingRole = GetRoleGrantingPermission(userRoles, action, currentPage);
            
            // Log to audit trail with role attribution
            var logMessage = $"{action} action taken by user {userId} via {grantingRole} role on page {currentPage}";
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
            
            // Set active role ID for audit logging
            HttpContext.Current.Session["ActiveRoleID"] = activeRoleId;
        }

        public static bool HasAnyRole(List<string> userRoles, params string[] requiredRoles)
        {
            return requiredRoles.Any(role => HasRole(userRoles, role));
        }

        public static bool HasAllRoles(List<string> userRoles, params string[] requiredRoles)
        {
            return requiredRoles.All(role => HasRole(userRoles, role));
        }
        
        /// <summary>
        /// Validates if a role can be assigned to a user without conflicts
        /// </summary>
        public static RoleValidationResult ValidateRoleAssignment(List<string> existingRoles, string newRole)
        {
            var result = new RoleValidationResult { IsValid = true };
            
            // Check if new role conflicts with existing roles
            if (RoleConflicts.ContainsKey(newRole))
            {
                var conflictingRoles = RoleConflicts[newRole].Where(role => existingRoles.Contains(role)).ToList();
                if (conflictingRoles.Any())
                {
                    result.IsValid = false;
                    result.ConflictingRoles = conflictingRoles;
                    result.Message = $"{newRole} role conflicts with existing roles: {string.Join(", ", conflictingRoles)}. {newRole} already includes these permissions.";
                }
            }
            
            // Check if existing roles conflict with new role
            foreach (var existingRole in existingRoles)
            {
                if (RoleConflicts.ContainsKey(existingRole) && RoleConflicts[existingRole].Contains(newRole))
                {
                    result.IsValid = false;
                    result.ConflictingRoles = new List<string> { existingRole };
                    result.Message = $"{newRole} role is redundant. {existingRole} already includes {newRole} permissions.";
                    break;
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Gets recommended role assignments based on user's needs
        /// </summary>
        public static List<string> GetRecommendedRoles(string primaryRole)
        {
            var recommendations = new List<string> { primaryRole };
            
            // Add complementary roles that don't conflict
            switch (primaryRole)
            {
                case "Faculty":
                    // Faculty can also be Articulation Officer without conflict
                    break;
                case "Articulation Officer":
                    // AO can also be Faculty without conflict
                    break;
                case "Student Intake Aide":
                    // Student Intake Aide is standalone
                    break;
                default:
                    // Higher roles (Initiator, Ambassador, Superuser) don't need additional roles
                    break;
            }
            
            return recommendations;
        }
    }
    
    public class RoleValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public List<string> ConflictingRoles { get; set; } = new List<string>();
    }
}
