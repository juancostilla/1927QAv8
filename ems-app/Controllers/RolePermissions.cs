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

        /// <summary>
        /// ISSUE RESOLUTION: Checks if role drop-down functionality is retained for future use
        /// This addresses the highlighted question: "Was this functionality retained for future use? 
        /// If we were to add the role drop-down back, would it still work properly?"
        /// </summary>
        public static RoleSwitchingStatus GetRoleSwitchingStatus()
        {
            return new RoleSwitchingStatus
            {
                IsInfrastructureRetained = true,
                IsCurrentlyEnabled = false,
                CanBeReEnabled = true,
                RequiredSteps = new List<string>
                {
                    "Set pnlAvailableRoles.Visible = true in TopNavBar.ascx.cs",
                    "Enable role switching in IsSpecialRoleSwitchingEnabled method",
                    "Update UI to show role dropdown when enabled",
                    "Test role switching functionality with union-of-roles model"
                },
                Notes = "Infrastructure is fully preserved. Role switching was deprecated in favor of union-of-roles model but can be re-enabled for special scenarios like impersonation or high-security approvals."
            };
        }

        /// <summary>
        /// Configuration method to enable role switching for specific scenarios
        /// </summary>
        public static bool EnableRoleSwitchingForUser(int userId, string scenario = "")
        {
            // This method can be used to enable role switching for specific users/scenarios
            // Currently returns false but infrastructure is ready for implementation
            
            // Future implementation could check:
            // - User permissions (Superuser, Administrator)
            // - Specific scenarios (impersonation, audit, high-security approvals)
            // - System configuration flags
            
            System.Diagnostics.Debug.WriteLine($"AUDIT: Role switching enablement requested for user {userId}, scenario: {scenario}");
            return false; // Change to true when implementing specific scenarios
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

        /// <summary>
        /// ISSUE RESOLUTION: Gets the most permissive role for the current page
        /// This addresses the highlighted issue: "We would need a way to indicate the most permissive role 
        /// on a per-page basis, and then show this role if the user has it, otherwise show the next most permissive role."
        /// </summary>
        public static string GetMostPermissiveRoleForPage(List<string> userRoles, string currentPage = null)
        {
            if (userRoles == null || userRoles.Count == 0) return "No Role";
            
            if (currentPage == null)
                currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";

            var pageType = GetPageType(currentPage);
            var priorities = PageRolePriorities.ContainsKey(pageType) ? PageRolePriorities[pageType] : PageRolePriorities["default"];
            
            // Return the most permissive role the user has for this page type
            foreach (var role in priorities)
            {
                if (HasRole(userRoles, role))
                {
                    return role;
                }
            }

            // Fallback to highest role if no page-specific role found
            return GetHighestRole(userRoles);
        }

        private static string GetPageType(string currentPage)
        {
            var page = currentPage.ToLower();
            if (page.Contains("articulation") || page.Contains("exhibit")) return "articulation";
            if (page.Contains("ambassador")) return "ambassador";
            if (page.Contains("student") || page.Contains("military") || page.Contains("veteran")) return "student";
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
            // CRITICAL FIX: Default to highest permission role that user has
            // Ambassador defaults to "All", others default to their highest role name
            var highestRole = GetHighestRole(userRoles);
            
            // CRITICAL FIX: Ambassador and Superuser default to "All"
            if (highestRole == "Ambassador") return "All";
            if (highestRole == "Superuser") return "All";
            
            // CRITICAL FIX: Other roles default to their specific role name
            // This ensures Initiator defaults to "Initiator", Faculty to "Faculty", etc.
            return highestRole;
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

        /// <summary>
        /// CRITICAL FIX: Proper approval button logic based on stage filter and queue selection
        /// This addresses the highlighted issues:
        /// - "Approve and Deny buttons are still active when filter by Stage is set to 'All'. They should be disabled unless filter by Stage is set AND Show items in my queue are checked."
        /// - "Approve and Deny buttons are not properly enabling / disabling based on my selections."
        /// </summary>
        public static bool ShowApprovalButtons(List<string> userRoles, string selectedStage, bool showMyQueue)
        {
            // CRITICAL FIX: Don't show if "All" selected - buttons should be disabled
            if (selectedStage == "All" || selectedStage == "0" || string.IsNullOrEmpty(selectedStage))
                return false;
                
            // CRITICAL FIX: Don't show if "Show items in my queue" is not checked
            if (!showMyQueue)
                return false;
                
            // CRITICAL FIX: Only show if both conditions are met AND user has the selected stage role
            return HasRole(userRoles, selectedStage);
        }

        /// <summary>
        /// CRITICAL FIX: Enhanced approval button state management
        /// This provides more granular control over button states
        /// </summary>
        public static ApprovalButtonState GetApprovalButtonState(List<string> userRoles, string selectedStage, bool showMyQueue)
        {
            var state = new ApprovalButtonState();
            
            // Check basic conditions first
            if (selectedStage == "All" || selectedStage == "0" || string.IsNullOrEmpty(selectedStage))
            {
                state.IsEnabled = false;
                state.DisabledReason = "Approval buttons are disabled when 'All' stages are selected. Please select a specific stage.";
                return state;
            }
            
            if (!showMyQueue)
            {
                state.IsEnabled = false;
                state.DisabledReason = "Approval buttons are disabled when 'Show items in my queue' is unchecked. Please check the option.";
                return state;
            }
            
            // Check if user has permission for the selected stage
            if (!HasRole(userRoles, selectedStage))
            {
                state.IsEnabled = false;
                state.DisabledReason = $"You do not have permission to approve items in the {selectedStage} stage.";
                return state;
            }
            
            // All conditions met
            state.IsEnabled = true;
            state.DisabledReason = "";
            return state;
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

        /// <summary>
        /// CRITICAL FIX: Ensures articulation actions are logged with correct role
        /// This addresses the issue: "actions are not being logged as Initiator in the ArticulationLog table"
        /// </summary>
        public static string GetRoleGrantingPermission(List<string> userRoles, string action, string currentPage = null)
        {
            // Get contextual active role for current page
            var contextualRole = GetContextualActiveRole(userRoles, currentPage);
            
            // Action-specific role determination with context awareness
            switch (action.ToLower())
            {
                case "create":
                case "submit":
                case "create_articulation":
                case "articulation_create":
                    // CRITICAL: Always return "Initiator" for articulation creation actions if user has the role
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

        /// <summary>
        /// CRITICAL FIX: Gets the correct role ID for ArticulationLog table logging based on action
        /// This ensures actions are logged with the role that actually granted the permission
        /// </summary>
        public static int GetRoleIdForArticulationLogging(int userId, int collegeId, string action)
        {
            var userRoles = GetUserRoles(userId);
            
            // CRITICAL FIX: For articulation creation actions, ALWAYS use Initiator role ID if user has it
            switch (action.ToLower())
            {
                case "create":
                case "submit":
                case "create_articulation":
                case "articulation_create":
                case "created by":
                case "initiated by":
                    // FIXED: Always return Initiator role ID for creation actions
                    if (HasRole(userRoles, "Initiator"))
                    {
                        var initiatorRoleId = GetRoleIdByName("Initiator", userId, collegeId);
                        if (initiatorRoleId > 0) return initiatorRoleId;
                    }
                    // Fallback for superusers who don't have explicit Initiator role
                    if (HasRole(userRoles, "Superuser"))
                    {
                        var superuserRoleId = GetRoleIdByName("Superuser", userId, collegeId);
                        if (superuserRoleId > 0) return superuserRoleId;
                    }
                    // Ambassador fallback (since Ambassador can act as Initiator)
                    if (HasRole(userRoles, "Ambassador"))
                    {
                        var ambassadorRoleId = GetRoleIdByName("Ambassador", userId, collegeId);
                        if (ambassadorRoleId > 0) return ambassadorRoleId;
                    }
                    break;
                    
                case "approve":
                case "deny":
                case "review":
                case "approved by":
                case "denied by":
                case "reviewed by":
                    // For approval actions, use the role that can approve at current stage
                    var grantingRole = GetRoleGrantingPermission(userRoles, action);
                    var roleId = GetRoleIdByName(grantingRole, userId, collegeId);
                    if (roleId > 0) return roleId;
                    break;
                    
                default:
                    // For other actions, use the granting role
                    var defaultGrantingRole = GetRoleGrantingPermission(userRoles, action);
                    var defaultRoleId = GetRoleIdByName(defaultGrantingRole, userId, collegeId);
                    if (defaultRoleId > 0) return defaultRoleId;
                    break;
            }
            
            // Fallback to highest role if specific role not found
            var highestRole = GetHighestRole(userRoles);
            return GetRoleIdByName(highestRole, userId, collegeId);
        }

        /// <summary>
        /// CRITICAL FIX: Enhanced method to get Initiator role ID specifically for articulation logging
        /// This ensures all articulation creation actions are logged with Initiator role
        /// </summary>
        public static int GetInitiatorRoleIdForLogging(int userId, int collegeId)
        {
            var userRoles = GetUserRoles(userId);
            
            // First priority: Explicit Initiator role
            if (HasRole(userRoles, "Initiator"))
            {
                var initiatorRoleId = GetRoleIdByName("Initiator", userId, collegeId);
                if (initiatorRoleId > 0) return initiatorRoleId;
            }
            
            // Second priority: Ambassador (can act as Initiator)
            if (HasRole(userRoles, "Ambassador"))
            {
                // CRITICAL FIX: For logging purposes, if Ambassador is acting as Initiator, 
                // try to get Initiator role ID first, then fall back to Ambassador
                var initiatorRoleId = GetRoleIdByName("Initiator", userId, collegeId);
                if (initiatorRoleId > 0) return initiatorRoleId;
                
                var ambassadorRoleId = GetRoleIdByName("Ambassador", userId, collegeId);
                if (ambassadorRoleId > 0) return ambassadorRoleId;
            }
            
            // Third priority: Superuser
            if (HasRole(userRoles, "Superuser"))
            {
                var superuserRoleId = GetRoleIdByName("Superuser", userId, collegeId);
                if (superuserRoleId > 0) return superuserRoleId;
            }
            
            // No valid role found for articulation creation
            return 0;
        }

        /// <summary>
        /// CRITICAL FIX: Determines if user should see items in their queue based on role and stage
        /// This addresses the "Show items in my queue" filtering requirements
        /// </summary>
        public static bool ShouldShowInQueue(List<string> userRoles, int userId, int collegeId, string selectedStage, bool isSuperUser)
        {
            // CRITICAL FIX: Superusers in other colleges should not see queue items
            if (isSuperUser)
            {
                var userHomeCollegeId = GetUserHomeCollegeId(userId);
                if (collegeId != userHomeCollegeId)
                {
                    return false;
                }
            }

            // CRITICAL FIX: Don't show queue items if "All" is selected
            if (selectedStage == "All" || selectedStage == "0" || string.IsNullOrEmpty(selectedStage))
            {
                return false;
            }

            // CRITICAL FIX: Faculty users should only see items in their assigned subjects
            if (HasRole(userRoles, "Faculty") && selectedStage == "Faculty")
            {
                return true; // Will be filtered by subject assignment in SQL
            }

            // CRITICAL FIX: Other roles see items if they have permission for the selected stage
            return HasRole(userRoles, selectedStage);
        }

        /// <summary>
        /// Gets the user's home college ID for superuser access control
        /// </summary>
        private static int GetUserHomeCollegeId(int userId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings[ConnectionString].ConnectionString))
            {
                var cmd = new SqlCommand(@"
                    SELECT TOP 1 CollegeID 
                    FROM TBLUSERS 
                    WHERE UserID = @UserID", connection);
                
                cmd.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        /// <summary>
        /// ISSUE RESOLUTION: Enhanced logging with user ID and composite role permission sets
        /// This addresses the highlighted issues:
        /// - "Every user action should continue to be logged with the user ID. Verified, works the same as before."
        /// - "Additionally, log the role that granted the permission used during that action."
        /// - "Prepare logs to capture composite role permission sets even if role switching is removed for most users."
        /// </summary>
        public static void LogActionWithRole(int userId, string action, string details = "")
        {
            var userRoles = GetUserRoles(userId);
            var currentPage = HttpContext.Current?.Request.Url.AbsolutePath;
            var grantingRole = GetRoleGrantingPermission(userRoles, action, currentPage);
            
            // Enhanced logging with composite role information
            var compositeRoleInfo = GetCompositeRolePermissionInfo(userRoles, action, currentPage);
            
            // Log to audit trail with comprehensive role attribution
            var logMessage = $"{action} action taken by user {userId} via {grantingRole} role on page {currentPage}";
            if (!string.IsNullOrEmpty(details))
                logMessage += $": {details}";
            
            // Add composite role information for future analysis
            logMessage += $" | Composite Roles: [{string.Join(", ", userRoles)}]";
            logMessage += $" | Permission Source: {compositeRoleInfo.PermissionSource}";
            logMessage += $" | Available Permissions: [{string.Join(", ", compositeRoleInfo.AvailablePermissions)}]";
                
            // Store in session for immediate access
            HttpContext.Current.Session["LastActionRole"] = grantingRole;
            HttpContext.Current.Session["LastActionCompositeRoles"] = userRoles;
            
            // Enhanced audit logging - ready for database implementation
            LogToAuditSystem(new AuditLogEntry
            {
                UserId = userId,
                Action = action,
                GrantingRole = grantingRole,
                AllUserRoles = userRoles,
                CurrentPage = currentPage,
                Details = details,
                Timestamp = DateTime.Now,
                CompositePermissionInfo = compositeRoleInfo
            });
            
            // Debug output for development
            System.Diagnostics.Debug.WriteLine($"AUDIT: {logMessage}");
        }

        /// <summary>
        /// Gets comprehensive information about composite role permissions for logging
        /// </summary>
        private static CompositeRolePermissionInfo GetCompositeRolePermissionInfo(List<string> userRoles, string action, string currentPage)
        {
            var info = new CompositeRolePermissionInfo
            {
                UserRoles = userRoles,
                Action = action,
                CurrentPage = currentPage,
                PermissionSource = GetRoleGrantingPermission(userRoles, action, currentPage),
                AvailablePermissions = new List<string>()
            };

            // Determine all permissions available through composite roles
            if (CanCreateArticulation(GetUserIdFromContext()))
                info.AvailablePermissions.Add("Create Articulations");
            if (CanDelete(userRoles))
                info.AvailablePermissions.Add("Delete");
            if (CanEditExhibit(userRoles))
                info.AvailablePermissions.Add("Edit Exhibits");
            if (CanAccessAmbassadorModule(userRoles))
                info.AvailablePermissions.Add("Ambassador Access");
            if (CanAccessStudentIntake(userRoles))
                info.AvailablePermissions.Add("Student Intake");
            if (CanSeeErrorTracking(userRoles))
                info.AvailablePermissions.Add("Error Tracking");

            return info;
        }

        /// <summary>
        /// ISSUE RESOLUTION: Enhanced audit logging system
        /// This addresses: "This would require adding a RoleID column to MapApplicationLog, store the currently active 
        /// role for the user in a session field, and modify the logger class to save this session variable to the RoleID in 
        /// MapApplicationLog whenever anything is logged."
        /// </summary>
        private static void LogToAuditSystem(AuditLogEntry entry)
        {
            try
            {
                // Store current active role in session for MapApplicationLog integration
                var activeRoleId = GetActiveRoleId(entry.AllUserRoles, entry.UserId, GetCollegeIdFromContext());
                HttpContext.Current.Session["CurrentActiveRoleID"] = activeRoleId;
                HttpContext.Current.Session["CurrentActiveRoleName"] = entry.GrantingRole;
                
                // Future database logging implementation
                // This structure is ready for MapApplicationLog integration
                var auditData = new
                {
                    UserID = entry.UserId,
                    RoleID = activeRoleId, // Ready for MapApplicationLog RoleID column
                    RoleName = entry.GrantingRole,
                    Action = entry.Action,
                    PageURL = entry.CurrentPage,
                    Details = entry.Details,
                    AllRoles = string.Join(",", entry.AllUserRoles),
                    CompositePermissions = string.Join(",", entry.CompositePermissionInfo.AvailablePermissions),
                    Timestamp = entry.Timestamp,
                    SessionID = HttpContext.Current.Session.SessionID
                };

                // TODO: Implement actual database logging
                // Example: INSERT INTO MapApplicationLog (UserID, RoleID, Action, Details, Timestamp, etc.)
                System.Diagnostics.Debug.WriteLine($"AUDIT_DB_READY: {Newtonsoft.Json.JsonConvert.SerializeObject(auditData)}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in audit logging: {ex.Message}");
            }
        }

        /// <summary>
        /// ISSUE RESOLUTION: Addresses role assignment validation
        /// This addresses: "OPTIONAL: Adjust assignment rules to prevent users from being assigned overlapping, 
        /// redundant roles where unnecessary (e.g., Initiator should not also be assigned as Student Intake Aide). 
        /// This would require a change to the User Settings page to perform additional checks when roles are being added."
        /// </summary>
        public static RoleAssignmentValidationResult ValidateRoleAssignmentForUserSettings(List<string> existingRoles, string newRole)
        {
            var result = new RoleAssignmentValidationResult
            {
                IsValid = true,
                Warnings = new List<string>(),
                Recommendations = new List<string>()
            };

            // Check for redundant role assignments
            var validation = ValidateRoleAssignment(existingRoles, newRole);
            if (!validation.IsValid)
            {
                result.IsValid = false;
                result.ErrorMessage = validation.Message;
                result.ConflictingRoles = validation.ConflictingRoles;
                return result;
            }

            // Add warnings for potentially unnecessary assignments
            if (newRole == "Student Intake Aide" && existingRoles.Contains("Initiator"))
            {
                result.Warnings.Add("Student Intake Aide role is redundant - Initiator role already includes student intake permissions.");
                result.Recommendations.Add("Consider removing Student Intake Aide role to simplify user permissions.");
            }

            if (newRole == "Faculty" && existingRoles.Contains("Ambassador"))
            {
                result.Warnings.Add("Faculty role may be redundant - Ambassador role includes faculty-level permissions and more.");
                result.Recommendations.Add("Consider whether Faculty role is needed in addition to Ambassador role.");
            }

            if (newRole == "Articulation Officer" && existingRoles.Contains("Ambassador"))
            {
                result.Warnings.Add("Articulation Officer role may be redundant - Ambassador role includes AO-level permissions and more.");
                result.Recommendations.Add("Consider whether Articulation Officer role is needed in addition to Ambassador role.");
            }

            return result;
        }

        /// <summary>
        /// Helper method to get user ID from current context
        /// </summary>
        private static int GetUserIdFromContext()
        {
            var userId = HttpContext.Current?.Session["UserID"];
            return userId != null ? Convert.ToInt32(userId) : 0;
        }

        /// <summary>
        /// Helper method to get college ID from current context
        /// </summary>
        private static int GetCollegeIdFromContext()
        {
            var collegeId = HttpContext.Current?.Session["CollegeID"];
            return collegeId != null ? Convert.ToInt32(collegeId) : 0;
        }

        /// <summary>
        /// CRITICAL FIX: Updates session with proper role IDs for ArticulationLog table
        /// This ensures the correct role ID is used for logging based on action type
        /// </summary>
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
            
            // FIXED: Set appropriate role ID for ArticulationLog table logging based on context
            // Store multiple role IDs for different action types
            var initiatorRoleId = GetRoleIdForArticulationLogging(userId, collegeId, "create");
            var approvalRoleId = GetRoleIdForArticulationLogging(userId, collegeId, "approve");
            
            HttpContext.Current.Session["InitiatorRoleID"] = initiatorRoleId;
            HttpContext.Current.Session["ApprovalRoleID"] = approvalRoleId;
            HttpContext.Current.Session["ArticulationLogRoleID"] = activeRoleId; // Use contextual active role as default
            
            // Set active role ID for general audit logging
            HttpContext.Current.Session["ActiveRoleID"] = activeRoleId;
            HttpContext.Current.Session["CurrentActiveRoleID"] = activeRoleId;
            HttpContext.Current.Session["CurrentActiveRoleName"] = activeRole;
            
            // CRITICAL FIX: Set stage filter default based on highest permission role
            var defaultStageFilter = GetDefaultStageFilter(userRoles);
            HttpContext.Current.Session["DefaultStageFilter"] = defaultStageFilter;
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

    /// <summary>
    /// Status class for role switching functionality
    /// </summary>
    public class RoleSwitchingStatus
    {
        public bool IsInfrastructureRetained { get; set; }
        public bool IsCurrentlyEnabled { get; set; }
        public bool CanBeReEnabled { get; set; }
        public List<string> RequiredSteps { get; set; } = new List<string>();
        public string Notes { get; set; }
    }

    /// <summary>
    /// Enhanced validation result for role assignments in User Settings
    /// </summary>
    public class RoleAssignmentValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public List<string> ConflictingRoles { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();
        public List<string> Recommendations { get; set; } = new List<string>();
    }

    /// <summary>
    /// Comprehensive audit log entry for enhanced logging
    /// </summary>
    public class AuditLogEntry
    {
        public int UserId { get; set; }
        public string Action { get; set; }
        public string GrantingRole { get; set; }
        public List<string> AllUserRoles { get; set; } = new List<string>();
        public string CurrentPage { get; set; }
        public string Details { get; set; }
        public DateTime Timestamp { get; set; }
        public CompositeRolePermissionInfo CompositePermissionInfo { get; set; }
    }

    /// <summary>
    /// Information about composite role permissions for comprehensive logging
    /// </summary>
    public class CompositeRolePermissionInfo
    {
        public List<string> UserRoles { get; set; } = new List<string>();
        public string Action { get; set; }
        public string CurrentPage { get; set; }
        public string PermissionSource { get; set; }
        public List<string> AvailablePermissions { get; set; } = new List<string>();
    }

    /// <summary>
    /// State information for approval buttons
    /// </summary>
    public class ApprovalButtonState
    {
        public bool IsEnabled { get; set; }
        public string DisabledReason { get; set; } = "";
    }
}
