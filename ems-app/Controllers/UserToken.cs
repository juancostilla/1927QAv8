using ems_app.Common.infrastructure;
using System.Data.SqlClient;

namespace ems_app.Controllers
{
    public class UserToken
    {
        public enum TokenPurpose
        {
            RememberThisDevice = 1,
            OneTimePasscode = 2,
            RecoveryOneTimePasscode = 3,
            SessionId = 4,
            RefreshToken = 5,
            AccountSetup = 6
        }

        public static void StoreToken(int userID, int? expirationNumberOfDays, int? expirationNumberOfMinutes, TokenPurpose tokenPurpose, string token)
        {
            var ipAddress = Security.IPAddressHelper.GetClientIPAddress();
            var userAgent = Security.UserAgentHelper.GetUserAgent();

            if (expirationNumberOfDays != null || expirationNumberOfMinutes != null)
            {
                expirationNumberOfMinutes = (expirationNumberOfMinutes ?? 0) + ((expirationNumberOfDays ?? 0) * 1440);
            }

            Database.ExecuteStoredProcedure("AddUserToken", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("Token", token),
                new SqlParameter("ExpirationNumberOfMinutes", expirationNumberOfMinutes),
                new SqlParameter("TokenPurposeID", (int)tokenPurpose),
                new SqlParameter("IPAddress", ipAddress),
                new SqlParameter("UserAgent", userAgent.RawValue)
            });
        }

        public static void UpdateSessionCollege(int userID, TokenPurpose tokenPurpose, string token, int sessionCollegeID)
        {
            Database.ExecuteStoredProcedure("UpdateUserTokenSessionCollege", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("TokenPurposeID", (int)tokenPurpose),
                new SqlParameter("Token", token),
                new SqlParameter("SessionCollegeID", sessionCollegeID)
            });
        }

        public static bool ValidateToken(int userID, string token, TokenPurpose tokenPurpose)
        {
            var ipAddress = Security.IPAddressHelper.GetClientIPAddress();
            var userAgent = Security.UserAgentHelper.GetUserAgent();

            var result = Database.ExecuteStoredProcedure("ValidateUserToken", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("Token", token),
                new SqlParameter("TokenPurposeID", (int)tokenPurpose),
                new SqlParameter("IPAddress", ipAddress),
                new SqlParameter("UserAgent", userAgent.RawValue),
            });

            bool validated = false;
            if (result.Rows.Count > 0)
            {
                validated = (bool)result.Rows[0]["Validated"];
            }

            return validated;
        }

        public static void DisableTokens(int userID, TokenPurpose tokenPurpose)
        {
            Database.ExecuteStoredProcedure("DisableUserTokens", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("TokenPurposeID", (int)tokenPurpose)
            });
        }
    }
}