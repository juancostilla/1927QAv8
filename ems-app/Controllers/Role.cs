using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;

namespace ems_app.Controllers
{
    public class Role
    {
        public class RoleData
        {
            public int RoleID { get; set; }
            public string RoleName { get; set; }
        }

        public static RoleData GetPrimaryRole(List<RoleData> roles)
        {
            if (roles == null || roles.Count == 0)
            {
                throw new ArgumentException("Role list cannot be null or empty");
            }

            // Example logic: return the role with the lowest RoleID (assuming it represents the highest priority)
            RoleData primaryRole = roles.OrderBy(r => r.RoleID).First();

            return primaryRole;
        }

        public static (int RolelID, string RoleName) GetRoleData(int college_id)
        {
            NORCODataContext db = new NORCODataContext();
            var minStageID = db.GetMinimumStageId(college_id);
            var stageData = db.GetStageDataByID(college_id, minStageID).ToList();
            int roleID = 0;
            string roleName = "";
            foreach (GetStageDataByIDResult item in stageData)
            {
                roleName = item.RoleName;
                roleID = item.RoleId;
            }
            return (roleID, roleName);
        }

        public static (int RolelID, string RoleName) GetInitiatorRoleData(int college_id)
        {
            var lookup = new Common.models.GenericLookup();
            var minStageID = lookup.GetMinimumStageId_NoBypassCheck(college_id);

            NORCODataContext db = new NORCODataContext();
            var stageData = db.GetStageDataByID(college_id, minStageID).ToList();

            int roleID = 0;
            string roleName = "";
            foreach (GetStageDataByIDResult item in stageData)
            {
                roleName = item.RoleName;
                roleID = item.RoleId;
            }
            return (roleID, roleName);
        }

        public static int InitiatorRoleIsAvailable(string userID)
        {
            const string connectionString = "NORCOConnectionString";
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = "SELECT CASE WHEN EXISTS ( SELECT * FROM ROLES_USER RU JOIN ROLES R ON RU.RoleID = R.RoleID JOIN Stages S ON R.RoleID = S.RoleId WHERE RU.UserID = @UserID AND S.[Order] = 1 ) THEN 1 ELSE 0 END ;";
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    result = (int)cmd.ExecuteScalar();
                }
                catch (SqlException ex)
                {
                    throw ex;
        public static List<string> GetPermissionsForRole(int roleID)
        {
            const string connectionString = "NORCOConnectionString";
            List<string> permissions = new List<string>();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    // Removed unnecessary check for table existence to improve performance
                    cmd.CommandText = @"
                        SELECT PermissionName + ':' + PermissionLevel AS Permission
                        FROM ROLE_PERMISSIONS
                        WHERE RoleID = @RoleID";
                    cmd.Parameters.AddWithValue("@RoleID", roleID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            permissions.Add(reader.GetString(0));
        public class RoleData
        {
            public int RoleID { get; set; }
            public string RoleName { get; set; }
        }

        public static RoleData GetPrimaryRole(List<RoleData> roles)
        {
            if (roles == null || roles.Count == 0)
            {
                throw new ArgumentException("Role list cannot be null or empty");
            }

            // Example logic: return the role with the lowest RoleID (assuming it represents the highest priority)
            RoleData primaryRole = roles.OrderBy(r => r.RoleID).First();

            return primaryRole;
        }
    }
}
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
            return permissions;
        }
    }
}
            return result;
        }

        public static (int RolelID, string RoleName) GetInitiatorRole(string userID)
        {
            const string connectionString = "NORCOConnectionString";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = "SELECT RU.RoleID, RoleName FROM ROLES_USER RU JOIN ROLES R ON RU.RoleID = R.RoleID JOIN Stages S ON R.RoleID = S.RoleId WHERE RU.UserID = @UserID AND S.[Order] = 1;";
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int roleID = reader.GetInt32(0); // Get the RoleID from the first column
                            string roleName = reader.GetString(1); // Get the RoleName from the second column
                            return (roleID, roleName);
                        }
                        else
                        {
                            throw new Exception("No data found");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
            throw new Exception("No data found");
        }
    }
}