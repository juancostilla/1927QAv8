using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;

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
                    SELECT r.RoleName 
                    FROM ROLES_USER ru 
                    JOIN ROLES r ON ru.RoleID = r.RoleID 
                    WHERE ru.UserID = @UserID", connection);
                cmd.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(reader.GetString(0)); // Use column index instead of column name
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

        public static bool HasRole(List<string> userRoles, string requiredRole)
        {
            return userRoles.Contains(requiredRole);
        }

        public static bool CanCreateArticulation(int userId)
        {
            var userRoles = GetUserRoles(userId);
            return HasRole(userRoles, "Initiator");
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

        public static bool ShowApprovalButtons(List<string> userRoles, string selectedStage, bool showMyQueue)
        {
            // Don't show if "All" selected or queue unchecked
            if (selectedStage == "All" || !showMyQueue)
                return false;
                
            // Show if user has the selected stage role
            return HasRole(userRoles, selectedStage);
        }
    }
}