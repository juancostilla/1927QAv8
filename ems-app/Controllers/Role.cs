using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using ems_app.Common; // Ensure the correct namespace is imported

namespace ems_app.Common
{
    public class GenericLookup
    {
        public int GetMinimumStageId_NoBypassCheck(int college_id)
        {
            // Placeholder implementation
            return 1; // Replace with actual logic
        }
    }
}

namespace ems_app.Controllers
{
    public class Role
    {
        public static (int RolelID, string RoleName) GetRoleData(int college_id)
        {
            const string connectionString = "NORCOConnectionString";
            int minStageID = 0;
            int roleID = 0;
            string roleName = "";

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();

                try
                {
                    // Get minimum stage ID
                    cmd.CommandText = "SELECT MIN([Order]) FROM Stages WHERE CollegeID = @CollegeID";
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        minStageID = Convert.ToInt32(result);
                    }

                    // Get stage data by college_id and minStageID
                    cmd.CommandText = "SELECT RoleId, RoleName FROM Stages WHERE CollegeID = @CollegeID AND [Order] = @Order";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    cmd.Parameters.AddWithValue("@Order", minStageID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roleID = reader.GetInt32(0);
                            roleName = reader.GetString(1);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }

            return (roleID, roleName);
        }

        public static (int RolelID, string RoleName) GetInitiatorRoleData(int college_id)
        {
            // Updated to use the correct namespace for GenericLookup
            var lookup = new Common.GenericLookup(); 
            var minStageID = lookup.GetMinimumStageId_NoBypassCheck(college_id);

            const string connectionString = "NORCOConnectionString";
            int roleID = 0;
            string roleName = "";

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();

                try
                {
                    cmd.CommandText = "SELECT RoleId, RoleName FROM Stages WHERE CollegeID = @CollegeID AND [Order] = @Order";
                    cmd.Parameters.AddWithValue("@CollegeID", college_id);
                    cmd.Parameters.AddWithValue("@Order", minStageID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roleID = reader.GetInt32(0);
                            roleName = reader.GetString(1);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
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
                }
            }
            return result;
        }

        public static List<(int RoleID, string RoleName)> GetAllRolesForUser(string userID)
        {
            var roles = new List<(int, string)>();
            const string connectionString = "NORCOConnectionString";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = "SELECT RU.RoleID, R.RoleName FROM ROLES_USER RU JOIN ROLES R ON RU.RoleID = R.RoleID WHERE RU.UserID = @UserID;";
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int roleID = reader.GetInt32(0);
                            string roleName = reader.GetString(1);
                            roles.Add((roleID, roleName));
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
            return roles;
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
        }
    } // Closing brace for the Role class
} // Closing brace for the namespace
