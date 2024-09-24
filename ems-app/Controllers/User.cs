using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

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
            public int RoleID { get; set; }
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
            public int AuthProvider { get; set; }
            public DateTime? TwoFactorActivationDate { get; set; }
            public string TwoFactorSecretKey { get; set; }
            public string BackupCodes { get; set; }
            public string RecoveryToken { get; set; }
            public DateTime? RecoveryTokenExpiration { get; set; }
            public bool Enable2FAForTesting { get; set; }
            public bool IsTestCollege { get; set; }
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
                AuthProvider = GetSafeValue<int>(reader, "AuthProvider"),
                TwoFactorActivationDate = GetSafeValue<DateTime?>(reader, "TwoFactorActivationDate"),
                TwoFactorSecretKey = GetSafeValue<string>(reader, "TwoFactorSecretKey"),
                BackupCodes = GetSafeValue<string>(reader, "BackupCodes"),
                RecoveryToken = GetSafeValue<string>(reader, "RecoveryToken"),
                RecoveryTokenExpiration = GetSafeValue<DateTime?>(reader, "RecoveryTokenExpiration"),
                Enable2FAForTesting = GetSafeValue<bool>(reader, "Enable2FAForTesting"),
                IsTestCollege = GetSafeValue<bool>(reader, "isTestCollege")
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
              bool? districtAdministrator, bool? twoFactorAuthentication, int? authProvider, bool? Enable2FAForTesting)
        {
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
                    cmd.Parameters.Add("@AutomaticNotify", SqlDbType.Bit).Value = automaticNotify ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@Welcome", SqlDbType.Bit).Value = welcome ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@SuperUser", SqlDbType.Bit).Value = superUser ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@DistrictAdministrator", SqlDbType.Bit).Value = districtAdministrator ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@TwoFactorAuthentication", SqlDbType.Bit).Value = twoFactorAuthentication ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@AuthProvider", SqlDbType.Int).Value = authProvider ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@Enable2FAForTesting", SqlDbType.Bit).Value = Enable2FAForTesting ?? (object)DBNull.Value;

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
                              int? roleID, int? userID, bool? automaticNotify, bool? welcome, bool? superUser,
                              bool? districtAdministrator, bool? twoFactorAuthentication, int? authProvider, bool? Enable2FAForTesting)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("UpdateUser", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = userName;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = password;
                    cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName;
                    cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value = email;
                    cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@AutomaticNotify", SqlDbType.Bit).Value = automaticNotify ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@Welcome", SqlDbType.Bit).Value = welcome ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@SuperUser", SqlDbType.Bit).Value = superUser ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@DistrictAdministrator", SqlDbType.Bit).Value = districtAdministrator ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@TwoFactorAuthentication", SqlDbType.Bit).Value = twoFactorAuthentication ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@AuthProvider", SqlDbType.Int).Value = authProvider ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@Enable2FAForTesting", SqlDbType.Bit).Value = Enable2FAForTesting ?? (object)DBNull.Value;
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
                        Console.WriteLine($"Error in UpdateUser: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static bool UpdateUserTwoFactorStatus(string userName, bool enabled, string secretKey, DateTime? activationDate, int authProvider)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("UpdateUserTwoFactorStatus", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@Enabled", enabled);
                    cmd.Parameters.AddWithValue("@SecretKey", secretKey);
                    cmd.Parameters.AddWithValue("@ActivationDate", activationDate);
                    cmd.Parameters.AddWithValue("@AuthProvider", authProvider);
                    try
                    {
                        connection.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in UpdateUserTwoFactorStatus: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static string GenerateBackupCodes(string userName)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GenerateBackupCodes", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    SqlParameter outputParam = new SqlParameter("@BackupCodes", SqlDbType.VarChar, 500);
                    outputParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        return outputParam.Value.ToString();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in GenerateBackupCodes: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static bool ValidateAndUseBackupCode(int userId, string backupCode)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("ValidateAndUseBackupCode", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@BackupCode", backupCode);
                    SqlParameter outputParam = new SqlParameter("@IsValid", SqlDbType.Bit);
                    outputParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        return (bool)outputParam.Value;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in ValidateAndUseBackupCode: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static string InitiateAccountRecovery(int userId)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("InitiateAccountRecovery", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    SqlParameter outputParam = new SqlParameter("@RecoveryToken", SqlDbType.VarChar, 100);
                    outputParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        return outputParam.Value.ToString();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in InitiateAccountRecovery: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static bool ValidateRecoveryToken(int userId, string recoveryToken)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("ValidateRecoveryToken", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@RecoveryToken", recoveryToken);
                    SqlParameter outputParam = new SqlParameter("@IsValid", SqlDbType.Bit);
                    outputParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);

                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        return (bool)outputParam.Value;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in ValidateRecoveryToken: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static bool DisableTwoFactorAuthentication(int userId)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("DisableTwoFactorAuthentication", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    try
                    {
                        connection.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in DisableTwoFactorAuthentication: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public static void Insert2FAActivityLog(string userName, string activityType, string details, DateTime? timeStamp)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("Insert2FAActivityLog", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userName);
                    cmd.Parameters.AddWithValue("@ActivityType", activityType);
                    cmd.Parameters.AddWithValue("@Details", details);
                    cmd.Parameters.AddWithValue("@Timestamp", timeStamp);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in Insert2FAActivityLog: {ex.Message}");
                        throw;
                    }
                }
            }
        }


    }
}