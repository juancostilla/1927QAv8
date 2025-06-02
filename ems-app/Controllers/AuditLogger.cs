using System;
using System.Data.SqlClient;
using System.Configuration;

namespace ems_app.Controllers
{
    public static class AuditLogger
    {
        private static string ConnectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

        public static void LogUserRoleSet(int userId, string roles)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO UserRoleAuditLog (UserID, Timestamp, ActionType, Roles) VALUES (@UserID, @Timestamp, @ActionType, @Roles)", connection))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("@ActionType", "initial_role_set");
                    cmd.Parameters.AddWithValue("@Roles", roles);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void LogUserAction(int userId, string actionType, string grantingRole, string additionalInfo = "")
        {
            string attributingRole = GetUnionOfRoles(userId);

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO UserActionAuditLog (UserID, Timestamp, ActionType, GrantingRole, AdditionalInfo, attributing_role) VALUES (@UserID, @Timestamp, @ActionType, @GrantingRole, @AdditionalInfo, @AttributingRole)", connection))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("@ActionType", actionType);
                    cmd.Parameters.AddWithValue("@GrantingRole", grantingRole);
                    cmd.Parameters.AddWithValue("@AdditionalInfo", additionalInfo);
                    cmd.Parameters.AddWithValue("@AttributingRole", attributingRole);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string GetUnionOfRoles(int userId)
        {
            var roleIds = GlobalUtil.GetUserRoleIDs(userId);
            var roleNames = new List<string>();

            foreach (var roleId in roleIds)
            {
                string roleName = GlobalUtil.GetRoleNameByID(roleId);
                if (!string.IsNullOrEmpty(roleName))
                {
                    roleNames.Add(roleName);
                }
            }

            return string.Join(",", roleNames);
        }

    }
}
