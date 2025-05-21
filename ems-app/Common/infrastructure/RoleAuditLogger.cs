using System;
using System.Collections.Generic; // Added this using directive
using System.Configuration;
using System.Data.SqlClient;

namespace ems_app.Common.infrastructure
{
    public class RoleAuditLogger
    {
        public static void LogUserAction(int userId, string action, string activeRole, string allRoles, string pageContext)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            string query = @"
                INSERT INTO UserActionLog (
                    UserID, 
                    Action, 
                    ActiveRole, 
                    AllRoles, 
                    PageContext, 
                    Timestamp,
                    PermissionContext
                ) VALUES (
                    @UserID, 
                    @Action, 
                    @ActiveRole, 
                    @AllRoles, 
                    @PageContext, 
                    @Timestamp,
                    @PermissionContext
                )";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@ActiveRole", activeRole);
                    cmd.Parameters.AddWithValue("@AllRoles", allRoles);
                    cmd.Parameters.AddWithValue("@PageContext", pageContext);
                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("@PermissionContext", GetPermissionContext(userId));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string GetPermissionContext(int userId)
        {
            var permissions = Controllers.UserRoles.GetCombinedPermissions(userId);
            var context = new List<string>();

            if (permissions.IsAdministrator) context.Add("Administrator");
            if (permissions.ReviewArticulations) context.Add("ReviewArticulations");
            if (permissions.IsArticulationOfficer) context.Add("ArticulationOfficer");
            if (permissions.SendArticulations) context.Add("SendArticulations");
            if (permissions.VRCStaff) context.Add("VRCStaff");

            return string.Join(", ", context);
        }

        public static string GetPermissionSource(int userId, string permission)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            string query = @"
                SELECT STRING_AGG(R.RoleName, ', ') 
                FROM ROLES R 
                JOIN ROLES_USER RU ON R.RoleID = RU.RoleID 
                WHERE RU.UserID = @UserID 
                AND (
                    (R.isAdministrator = 1 AND @Permission = 'Administrator') OR
                    (R.ReviewArticulations = 1 AND @Permission = 'ReviewArticulations') OR
                    (R.isArticulationOfficer = 1 AND @Permission = 'ArticulationOfficer') OR
                    (R.SendArticulations = 1 AND @Permission = 'SendArticulations') OR
                    (R.VRCStaff = 1 AND @Permission = 'VRCStaff')
                )";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Permission", permission);

                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    return result?.ToString() ?? "Unknown";
                }
            }
        }

        public static void LogPermissionCheck(int userId, string permission, bool granted)
        {
            LogUserAction(
                userId,
                $"Permission Check: {permission}",
                granted ? "Granted" : "Denied",
                GetPermissionSource(userId, permission),
                $"Permission: {permission}"
            );
        }
    }
}
