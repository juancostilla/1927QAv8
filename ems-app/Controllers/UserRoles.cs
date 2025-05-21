using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ems_app.Logging; // Ensure this namespace is included at the top of the file

// Add this namespace or class definition for RoleAuditLogger
namespace ems_app.Logging
{
    public static class RoleAuditLogger
    {
        public static void LogUserAction(int userID, string action, string role, string roles, string context)
        {
            // Implement logging logic here
            Console.WriteLine($"UserID: {userID}, Action: {action}, Role: {role}, Roles: {roles}, Context: {context}");
        }

        public static string GetPermissionSource(int userID, string permission)
        {
            // Implement logic to determine which role granted the permission
            return "SomeRole"; // Placeholder
        }
    }
}

namespace ems_app.Controllers
{
    public class UserRoles
    {
        private static string ConnectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

        public class RolePermissions
        {
            public bool IsAdministrator { get; set; }
            public bool ReviewArticulations { get; set; }
            public bool IsArticulationOfficer { get; set; }
            public bool SendArticulations { get; set; }
            public bool VRCStaff { get; set; }
        }

        public static List<(int RoleID, string RoleName, RolePermissions Permissions)> GetUserRolesWithPermissions(int userID)
        {
            var roles = new List<(int RoleID, string RoleName, RolePermissions Permissions)>();
            
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = @"
                        SELECT R.RoleID, R.RoleName, 
                               R.isAdministrator, R.ReviewArticulations,
                               R.isArticulationOfficer, R.SendArticulations,
                               R.VRCStaff
                        FROM ROLES_USER RU 
                        JOIN ROLES R ON RU.RoleID = R.RoleID 
                        WHERE RU.UserID = @UserID";
                    
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var permissions = new RolePermissions
                            {
                                IsAdministrator = reader.GetBoolean(reader.GetOrdinal("isAdministrator")),
                                ReviewArticulations = reader.GetBoolean(reader.GetOrdinal("ReviewArticulations")),
                                IsArticulationOfficer = reader.GetBoolean(reader.GetOrdinal("isArticulationOfficer")),
                                SendArticulations = reader.GetBoolean(reader.GetOrdinal("SendArticulations")),
                                VRCStaff = reader.GetBoolean(reader.GetOrdinal("VRCStaff"))
                            };

                            roles.Add((
                                reader.GetInt32(reader.GetOrdinal("RoleID")),
                                reader.GetString(reader.GetOrdinal("RoleName")),
                                permissions
                            ));
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error getting user roles with permissions", ex);
                }
            }
            return roles;
        }

        public static RolePermissions GetCombinedPermissions(int userID)
        {
            var roles = GetUserRolesWithPermissions(userID);
            
            // Union of all permissions from assigned roles
            var combinedPermissions = new RolePermissions
            {
                IsAdministrator = roles.Any(r => r.Permissions.IsAdministrator),
                ReviewArticulations = roles.Any(r => r.Permissions.ReviewArticulations),
                IsArticulationOfficer = roles.Any(r => r.Permissions.IsArticulationOfficer),
                SendArticulations = roles.Any(r => r.Permissions.SendArticulations),
                VRCStaff = roles.Any(r => r.Permissions.VRCStaff)
            };

            // Log the combined permissions for audit
            RoleAuditLogger.LogUserAction(
                userID,
                "GetCombinedPermissions",
                "Combined",
                string.Join(", ", roles.Select(r => r.RoleName)),
                "Permission Evaluation"
            );

            return combinedPermissions;
        }

        public static string GetMostPermissiveRole(int userID, string currentPage)
        {
            var roles = GetUserRolesWithPermissions(userID);
            string activeRole;

            // Context-based role display logic
            if (currentPage.IndexOf("articulation", StringComparison.OrdinalIgnoreCase) >= 0 && 
                roles.Any(r => r.RoleName == "Initiator"))
            {
                activeRole = "Initiator";
            }
            else if (currentPage.IndexOf("ambassador", StringComparison.OrdinalIgnoreCase) >= 0 && 
                     roles.Any(r => r.RoleName == "Ambassador"))
            {
                activeRole = "Ambassador";
            }
            else
            {
                // Default to the role with most permissions for display
                activeRole = roles.OrderByDescending(r => 
                    (r.Permissions.IsAdministrator ? 1 : 0) +
                    (r.Permissions.IsArticulationOfficer ? 1 : 0) +
                    (r.Permissions.ReviewArticulations ? 1 : 0) +
                    (r.Permissions.SendArticulations ? 1 : 0) +
                    (r.Permissions.VRCStaff ? 1 : 0)
                ).First().RoleName;
            }

            // Log the active role determination
            RoleAuditLogger.LogUserAction(
                userID,
                "GetMostPermissiveRole",
                activeRole,
                string.Join(", ", roles.Select(r => r.RoleName)),
                currentPage
            );

            return activeRole;
        }

        public static bool HasPermission(int userID, string permission)
        {
            var combinedPermissions = GetCombinedPermissions(userID);
            bool hasPermission = false;

            switch (permission.ToLower())
            {
                case "administrator":
                    hasPermission = combinedPermissions.IsAdministrator;
                    break;
                case "reviewarticulations":
                    hasPermission = combinedPermissions.ReviewArticulations;
                    break;
                case "articulationofficer":
                    hasPermission = combinedPermissions.IsArticulationOfficer;
                    break;
                case "sendarticulations":
                    hasPermission = combinedPermissions.SendArticulations;
                    break;
                case "vrcstaff":
                    hasPermission = combinedPermissions.VRCStaff;
                    break;
            }

            if (hasPermission)
            {
                // Log which role(s) granted the permission
                var grantingRole = RoleAuditLogger.GetPermissionSource(userID, permission);
                RoleAuditLogger.LogUserAction(
                    userID,
                    "PermissionCheck",
                    grantingRole,
                    string.Join(", ", GetUserRolesWithPermissions(userID).Select(r => r.RoleName)),
                    $"Permission: {permission}"
                );
            }

            return hasPermission;
        }
    }
}
