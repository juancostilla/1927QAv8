﻿using System;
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

        public static (int RoleID, string RoleName) GetInitiatorRole(string userID)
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
                            int roleID = reader.GetInt32(0);
                            string roleName = reader.GetString(1);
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

        public static List<(int RoleID, string RoleName)> GetAllRolesForUser(string userID)
        {
            var roles = new List<(int RoleID, string RoleName)>();
            const string connectionString = "NORCOConnectionString";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = @"
                        SELECT RU.RoleID, R.RoleName 
                        FROM ROLES_USER RU 
                        JOIN ROLES R ON RU.RoleID = R.RoleID 
                        WHERE RU.UserID = @UserID";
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

        public static bool HasOverlappingRoles(string userID)
        {
            const string connectionString = "NORCOConnectionString";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionString].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = @"
                        SELECT COUNT(*) 
                        FROM ROLES_USER RU1
                        JOIN ROLES_USER RU2 ON RU1.UserID = RU2.UserID AND RU1.RoleID <> RU2.RoleID
                        WHERE RU1.UserID = @UserID
                        AND RU1.RoleID IN (SELECT RoleID FROM ROLES WHERE RoleName IN ('Initiator', 'Student Intake Aide'))
                        AND RU2.RoleID IN (SELECT RoleID FROM ROLES WHERE RoleName IN ('Initiator', 'Student Intake Aide'))";
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
              }

        // New method to get permissions for a role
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
                    // Check if the RolePermissions table exists before querying
                    cmd.CommandText = @"
                        IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'RolePermissions')
                        BEGIN
                            SELECT PermissionName FROM RolePermissions WHERE RoleID = @RoleID
                        END
                        ELSE
                        BEGIN
                            THROW 50000, 'RolePermissions table does not exist in the database.', 1;
                        END";
                    cmd.Parameters.AddWithValue("@RoleID", roleID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            permissions.Add(reader.GetString(0));
                        }
                    }
        }
    }
}
