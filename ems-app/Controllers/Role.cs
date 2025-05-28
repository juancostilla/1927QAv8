﻿﻿﻿using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;

namespace ems_app.Controllers
{
    public class Role
    {
        public static (int RoleID, string RoleName) GetRoleData(int college_id)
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

        public static (int RoleID, string RoleName) GetInitiatorRoleData(int college_id)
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
                }
            }
            return result;
        }

        internal static string GetRoleNameById(int roleId)
        {
            const string connectionString = "NORCOConnectionString";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = "SELECT RoleName FROM ROLES WHERE RoleID = @RoleID";
                    cmd.Parameters.AddWithValue("@RoleID", roleId);
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return result.ToString();
                    }
                    return string.Empty;
                }
                catch (SqlException ex)
                {
                    throw new Exception("Database error in GetRoleNameById: " + ex.Message, ex);
                }
            }
        }

        // Added missing method: GetAllRolesForUser
        public static List<RoleInfo> GetAllRolesForUser(string userID)
        {
            var roles = new List<RoleInfo>();
            const string connectionString = "NORCOConnectionString";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = @"
                        SELECT R.RoleID, R.RoleName
                        FROM ROLES_USER RU
                        JOIN ROLES R ON RU.RoleID = R.RoleID
                        WHERE RU.UserID = @UserID";
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(new RoleInfo
                            {
                                RoleID = reader.GetInt32(0),
                                RoleName = reader.GetString(1)
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("Database error in GetAllRolesForUser: " + ex.Message, ex);
                }
            }
            return roles;
        }


        // Added missing method: GetPermissionsForRole
        public static List<string> GetPermissionsForRole(int roleID)
        {
            var permissions = new List<string>();
            const string connectionString = "NORCOConnectionString";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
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
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("Database error in GetPermissionsForRole: " + ex.Message, ex);
                }
            }
            return permissions;
        }

        // Added missing method: GetInitiatorRole
        public static (int RoleID, string RoleName) GetInitiatorRole(string userID)
        {
            const string connectionString = "NORCOConnectionString";
            int roleID = 0;
            string roleName = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = @"
                        SELECT TOP 1 R.RoleID, R.RoleName
                        FROM ROLES_USER RU
                        JOIN ROLES R ON RU.RoleID = R.RoleID
                        JOIN Stages S ON R.RoleID = S.RoleId
                        WHERE RU.UserID = @UserID AND S.[Order] = 1";
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            roleID = reader.GetInt32(0);
                            roleName = reader.GetString(1);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("Database error in GetInitiatorRole: " + ex.Message, ex);
                }
            }
            return (roleID, roleName);
        }
    }
}
