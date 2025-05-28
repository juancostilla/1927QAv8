using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using ems_app.Common.infrastructure;
using static ems_app.Controllers.User.UserData;


namespace ems_app.Controllers
{
    public class User
    {
        public class UserData
        {
            public int UserID { get; set; }
            public string UserName { get; set; }
            public string Password { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public DateTime? CreatedDate { get; set; }
            public DateTime? LastLoginDate { get; set; }
            public int? RoleID { get; set; }
            public int? CollegeID { get; set; }
            public int? StageID { get; set; }
            public string College { get; set; }
            public string CollegeAbbreviation { get; set; }
            public string CollegeLogo { get; set; }
            public string StyleSheet { get; set; }
            public bool PendingDataIntake { get; set; }
            public string RoleName { get; set; }
            public bool IsAdministrator { get; set; }
            public bool ReviewArticulations { get; set; }
            public bool IsArticulationOfficer { get; set; }
            public bool AutomaticNotify { get; set; }
            public bool AdminUser { get; set; }
            public bool Welcome { get; set; }
            public bool SuperUser { get; set; }
            public bool DistrictAdministrator { get; set; }
            public bool ChangedPassword { get; set; }
            public bool TwoFactorAuthentication { get; set; }
            public DateTime? TwoFactorActivationDate { get; set; }
            public string TwoFactorSecretKey { get; set; }
            public bool? Enable2FAForTesting { get; set; }
            public bool? TwoFactorRememberThisDevice { get; set; }
            public TwoFactorAuthentication.TwoFactorAuthenticationMethod? TwoFactorAuthenticationMethodID { get; set; }
            public bool IsTestCollege { get; set; }
            public bool SystemMaintenanceAccess { get; set; }
            public bool AcceptedTOS { get; set; }
        }
        public static int CheckPassword(string user_name, string pwd)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckPassword] ('{user_name}','{pwd}');";
                    result = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }
        public static bool CheckChangedPassword(int user_id)
        {
            bool exists = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckPasswordChanged] ({user_id});";
                    exists = ((bool)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }
        public static string GetUser(string email)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand(string.Format("SELECT U.[UserName],U.[Password],C.College,R.RoleName FROM [dbo].[TBLUSERS] U LEFT JOIN LookupColleges C ON U.CollegeID = C.CollegeID LEFT OUTER JOIN ROLES R ON U.RoleID = R.RoleID WHERE U.[Email] = '{0}'", email), connection);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                connection.Open();
                var _body = "";
                var decryptedPwd = String.Empty;
                var siteName = String.Empty;
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decryptedPwd = GlobalUtil.Decrypt(row["Password"].ToString().Trim());
                        siteName = HttpContext.Current.Request.Url.Host;
                        _body += $"<p>College : {row["College"].ToString().Trim()}</p><p>Role : {row["RoleName"].ToString().Trim()}</p><p>Username : {row["UserName"].ToString().Trim()}</p><p>Password : {decryptedPwd}</p>";
                    }
                }
                _body += $"<br /> <a href='{siteName}/modules/security/Login.aspx'>Click here to Sign into MAP</a>";
                return _body;
            }
        }

        public static  UserData GetUserDataByUserName(string userName, int appId)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetUserDataByUserName", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@AppID", appId);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapUserData(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in GetUserDataByUserName: {ex.Message}");
                        throw;
                    }
                }
            }
            return null;
        }

        public static UserData GetUserDataById(int userId)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetUserDataByID", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapUserData(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in GetUserDataById: {ex.Message}");
                        throw;
                    }
                }
            }
            return null;
        }

        public  static UserData MapUserData(SqlDataReader reader)
        {
            return new UserData
            {
                UserID = GetSafeValue<int>(reader, "UserID"),
                UserName = GetSafeValue<string>(reader, "UserName"),
                Password = GetSafeValue<string>(reader, "Password"),
                FirstName = GetSafeValue<string>(reader, "FirstName"),
                LastName = GetSafeValue<string>(reader, "LastName"),
                Email = GetSafeValue<string>(reader, "Email"),
                CreatedDate = GetSafeValue<DateTime?>(reader, "CreatedDate"),
                LastLoginDate = GetSafeValue<DateTime?>(reader, "LastLoginDate"),
                RoleID = GetSafeValue<int>(reader, "RoleID"),
                CollegeID = GetSafeValue<int?>(reader, "CollegeID"),
                StageID = GetSafeValue<int?>(reader, "StageID"),
                College = GetSafeValue<string>(reader, "College"),
                CollegeAbbreviation = GetSafeValue<string>(reader, "CollegeAbbreviation"),
                CollegeLogo = GetSafeValue<string>(reader, "CollegeLogo"),
                StyleSheet = GetSafeValue<string>(reader, "StyleSheet"),
                PendingDataIntake = GetSafeValue<bool>(reader, "PendingDataIntake"),
                RoleName = GetSafeValue<string>(reader, "RoleName"),
                IsAdministrator = GetSafeValue<bool>(reader, "isAdministrator"),
                ReviewArticulations = GetSafeValue<bool>(reader, "reviewArticulations"),
                IsArticulationOfficer = GetSafeValue<bool>(reader, "isArticulationOfficer"),
                AutomaticNotify = GetSafeValue<bool>(reader, "AutomaticNotify"),
                AdminUser = GetSafeValue<bool>(reader, "AdminUser"),
                Welcome = GetSafeValue<bool>(reader, "Welcome"),
                SuperUser = GetSafeValue<bool>(reader, "SuperUser"),
                DistrictAdministrator = GetSafeValue<bool>(reader, "DistrictAdministrator"),
                ChangedPassword = GetSafeValue<bool>(reader, "ChangedPassword"),
                TwoFactorAuthentication = GetSafeValue<bool>(reader, "TwoFactorAuthentication"),
                TwoFactorActivationDate = GetSafeValue<DateTime?>(reader, "TwoFactorActivationDate"),
                TwoFactorSecretKey = GetSafeValue<string>(reader, "TwoFactorSecretKey"),
                Enable2FAForTesting = GetSafeValue<bool>(reader, "Enable2FAForTesting"),
                TwoFactorRememberThisDevice = GetSafeValue<bool>(reader, "TwoFactorRememberThisDevice"),
                TwoFactorAuthenticationMethodID = (TwoFactorAuthentication.TwoFactorAuthenticationMethod?)GetSafeValue<int>(reader, "TwoFactorAuthenticationMethodID"),
                IsTestCollege = GetSafeValue<bool>(reader, "isTestCollege"),
                SystemMaintenanceAccess = GetSafeValue<bool>(reader, "SystemMaintenanceAccess"),
                AcceptedTOS = GetSafeValue<bool>(reader, "AcceptedTOS")
            };
        }

        public static T GetSafeValue<T>(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
            {
                return default(T);
            }

            object value = reader.GetValue(ordinal);

            if (typeof(T) == typeof(DateTime?))
            {
                return (T)(object)((DateTime?)value);
            }

            return (T)Convert.ChangeType(value, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
        }

        public static int InsertUser(string userName, string password, string firstName, string lastName, string email,
              int? roleID, int? collegeID, bool? automaticNotify, bool? welcome, bool? superUser,
              bool? districtAdministrator, bool? enable2FAForTesting)
        {
            // Define conflicting roles by name
            var conflictingRolePairs = new List<(string, string)>
            {
                ("Initiator", "Student Intake Aide"),
                ("Student Intake Aide", "Initiator")
            };

            // Check for conflicting roles if roleID is provided
            if (roleID.HasValue)
            {
                // Since this is a new user, no existing roles, so no conflict check needed here
                // But if needed, could add logic here for other constraints
            }

            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("InsertUser", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = userName;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = password;
                    cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName;
                    cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = email;
                    cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = collegeID ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@AutomaticNotify", SqlDbType.Bit).Value = automaticNotify ?? false;
                    cmd.Parameters.Add("@Welcome", SqlDbType.Bit).Value = welcome ?? false;
                    cmd.Parameters.Add("@SuperUser", SqlDbType.Bit).Value = superUser ?? false;
                    cmd.Parameters.Add("@DistrictAdministrator", SqlDbType.Bit).Value = districtAdministrator ?? false;
                    cmd.Parameters.Add("@Enable2FAForTesting", SqlDbType.Bit).Value = enable2FAForTesting ?? false;

                    SqlParameter outputParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
                    outputParameter.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(outputParameter);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        return (int)outputParameter.Value;
                    }
                    catch (Exception ex)
                    {
                        // Log the exception
                        Console.WriteLine($"Error in InsertUser: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static int UpdateUser(string userName, string password, string firstName, string lastName, string email,
                              int? roleID, int userID, bool? automaticNotify, bool? welcome, bool? superUser,
                              bool? districtAdministrator, bool? Enable2FAForTesting)
        {
            // Define conflicting roles by name
            var conflictingRolePairs = new List<(string, string)>
            {
                ("Initiator", "Student Intake Aide"),
                ("Student Intake Aide", "Initiator")
            };

            // Check for conflicting roles
            if (roleID.HasValue)
            {
                var existingRoles = Role.GetAllRolesForUser(userID.ToString());
                string newRoleName = Role.GetRoleNameById(roleID.Value);

                foreach (var existingRole in existingRoles)
                {
                    foreach (var conflictPair in conflictingRolePairs)
                    {
                        if ((existingRole.RoleName == conflictPair.Item1 && newRoleName == conflictPair.Item2) ||
                            (existingRole.RoleName == conflictPair.Item2 && newRoleName == conflictPair.Item1))
                        {
                            // Conflict detected, return -1 as error code
                            return -1;
                        }
                    }
                }
            }

            var userData = new UserData
            {
                UserName = userName,
                Password = password,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                RoleID = roleID,
                UserID = userID,
                AutomaticNotify = automaticNotify ?? false,
                Welcome = welcome ?? false,
                SuperUser = superUser ?? false,
                DistrictAdministrator = districtAdministrator ?? false,
                Enable2FAForTesting = Enable2FAForTesting
            };

            return UpdateUser(userData);
        }

        public static int UpdateNotSuperUser(string userName,string firstName, string lastName, string email,
                            int? roleID, int userID, bool? automaticNotify, bool? welcome, bool? superUser,
                            bool? districtAdministrator, bool? Enable2FAForTesting)
        {
            var userData = new UserData
            {
                UserName = userName,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                RoleID = roleID,
                UserID = userID,
                AutomaticNotify = automaticNotify ?? false,
                Welcome = welcome ?? false,
                SuperUser = superUser ?? false,
                DistrictAdministrator = districtAdministrator ?? false,
                Enable2FAForTesting = Enable2FAForTesting
            };

            return UpdateNotSuperUser(userData);
        }

        public static int UpdateUser(UserData userData)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@UserName", userData.UserName),
                new SqlParameter("@Password", userData.Password),
                new SqlParameter("@FirstName", userData.FirstName),
                new SqlParameter("@LastName", userData.LastName),
                new SqlParameter("@Email", userData.Email),
                new SqlParameter("@RoleID", userData.RoleID),
                new SqlParameter("@UserID", userData.UserID),
                new SqlParameter("@AutomaticNotify", userData.AutomaticNotify),
                new SqlParameter("@Welcome", userData.Welcome),
                new SqlParameter("@SuperUser", userData.SuperUser),
                new SqlParameter("@DistrictAdministrator", userData.DistrictAdministrator),
                new SqlParameter("@Enable2FAForTesting", userData.Enable2FAForTesting),
                new SqlParameter("@TwoFactorRememberThisDevice", userData.TwoFactorRememberThisDevice),
                new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue }
            };

            Database.ExecuteStoredProcedure("UpdateUser", parameters);
            var returnValue = Database.GetParameterValue(parameters, "@ReturnValue");
            return (int)returnValue;
        }

        public static int UpdateNotSuperUser(UserData userData)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@UserName", userData.UserName),
                new SqlParameter("@FirstName", userData.FirstName),
                new SqlParameter("@LastName", userData.LastName),
                new SqlParameter("@Email", userData.Email),
                new SqlParameter("@RoleID", userData.RoleID),
                new SqlParameter("@UserID", userData.UserID),
                new SqlParameter("@AutomaticNotify", userData.AutomaticNotify),
                new SqlParameter("@Welcome", userData.Welcome),
                new SqlParameter("@SuperUser", userData.SuperUser),
                new SqlParameter("@DistrictAdministrator", userData.DistrictAdministrator),
                new SqlParameter("@Enable2FAForTesting", userData.Enable2FAForTesting),
                new SqlParameter("@TwoFactorRememberThisDevice", userData.TwoFactorRememberThisDevice),
                new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue }
            };

            Database.ExecuteStoredProcedure("UpdateNotSuperUser", parameters);
            var returnValue = Database.GetParameterValue(parameters, "@ReturnValue");
            return (int)returnValue;
        }

        public static void DeleteFacultySubjects(int user_id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "DELETE FROM  [dbo].[UserSubjects] WHERE UserID = @UserID";

                using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                {
                    cmd.Parameters.AddWithValue("@UserID", user_id);

                    try
                    {
                        connection.Open();
                        int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());

                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
        }
    }
}