using ems_app.Common.infrastructure;
using OtpNet;
using QRCoder;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;

namespace ems_app.Controllers
{
    public class TwoFactorAuthentication
    {
        public enum TwoFactorTokenPurpose
        {
            RememberThisDevice = 1
        }

        private static string EncryptionKey
        {
            get { return ConfigurationManager.AppSettings["2FAEncryptionKey"]; }
        }

        public static bool VerifyTwoFactorCode(string secretKey, string totpCode)
        {
            var otp = new Totp(Base32Encoding.ToBytes(secretKey));
            var result = otp.VerifyTotp(totpCode, out _, new VerificationWindow(1, 1));
            return result;
        }

        public static string GenerateSecretKey()
        {
            byte[] secretKey = KeyGeneration.GenerateRandomKey(20);
            string base32Secret = Base32Encoding.ToString(secretKey);
            return base32Secret;
        }

        public static string GenerateQrCode(string username, string secretKey)
        {
            string issuer = "MAP";
            string provisionUrl = $"otpauth://totp/{issuer}:{username}?secret={secretKey}&issuer={issuer}";
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(provisionUrl, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(10);

            using (MemoryStream ms = new MemoryStream())
            {
                qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                byte[] byteImage = ms.ToArray();
                return "data:image/png;base64," + Convert.ToBase64String(byteImage);
            }
        }

        public static string EncryptTwoFactorValue(string valueToEncrypt)
        {
            return Security.Encrypt(valueToEncrypt, EncryptionKey);
        }

        public static string DecryptTwoFactorValue(string valueToDecrypt)
        {
            return Security.Decrypt(valueToDecrypt, EncryptionKey);
        }

        public static void ActivateTwoFactor(int userID, string secretKey, int? authProvider)
        {
            UpdateUserTwoFactorStatus(userID, true, EncryptTwoFactorValue(secretKey), authProvider);
            LogActivity(userID, "2FA Setup", "Two-Factor Authentication set up successfully");
        }

        public static void DeactivateTwoFactor(int userID)
        {
            UpdateUserTwoFactorStatus(userID, false, null, null);
            LogActivity(userID, "2FA Deactivation", "Two-Factor Authentication deactivated successfully");
        }

        public static bool SendRecoveryEmail(string email, string userName, out string userMessage)
        {
            try
            {
                var user = User.GetUserDataByUserName(userName, 1);

                if (email != user.Email)
                {
                    userMessage = "We're sorry, but we were unable to verify your email address. For security purposes, the email address entered must match the email address associated with your account.";
                    return false;
                }

                var sbBody = new StringBuilder();
                var loginUrl = Setting.GetLoginUrl();
                sbBody.Append($"Dear {user.FirstName},<br/><br/>");
                sbBody.Append($"<p>Two-factor authentication has been deactivated on your account. You may remove existing authenticator accounts for MAP ({userName}) from your device.</p>");
                sbBody.Append($"<p>Please click <a href=\"{loginUrl}\">here</a> here to log into MAP. After logging in, you will be guided through re-enrolling in two-factor authentication.</p>");

                var _subject = "Reset Two-Factor Authentication";
                var _body = sbBody.ToString();
                var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
                var _to = user.Email;
                var _cc = GlobalUtil.ReadSetting("SystemNotificationEmail");
                var _isBodyHtml = true;
                if (GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml))
                {
                    userMessage = "Recovery instructions have been sent to your email.";
                    LogActivity(userName, "2FA Recovery Email", "Recovery email sent successfully");
                    return true;
                }
                else
                {
                    userMessage = "An error occurred while sending the email. Please try again or contact support.";
                    LogActivity(userName, "2FA Recovery Email", "Unable to send recovery email. Error occurred in GlobalUtil.SendEmail. Check application log for exception.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                userMessage = "An error occurred while sending the email. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, $"User Name: {userName}, Email: {email}", 1, 0, 0);
                LogActivity(userName, "2FA Recovery Email", "Unable to send recovery email. Exception: " + userMessage);
                return false;
            }
        }

        public static string CreateUserTwoFactorToken(int userID, int? expirationNumberOfDays, TwoFactorTokenPurpose twoFactorTokenPurpose)
        {
            var token = Security.GenerateSecureToken();
            var ipAddress = Security.IPAddressHelper.GetClientIPAddress();
            var userAgent = Security.UserAgentHelper.GetUserAgent();

            Database.ExecuteStoredProcedure("AddUserTwoFactorToken", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("Token", token),
                new SqlParameter("ExpirationNumberOfDays", expirationNumberOfDays),
                new SqlParameter("TwoFactorTokenPurposeID", (int)twoFactorTokenPurpose),
                new SqlParameter("IPAddress", ipAddress),
                new SqlParameter("UserAgent", userAgent.RawValue)
            });
            return token;
        }

        public static bool ValidateUserTwoFactorToken(int userID, string token, TwoFactorTokenPurpose twoFactorTokenPurpose, 
            bool validateIPAddress, bool validateUserAgent, bool disableTokenAfterValidation = false)
        {
            var ipAddress = Security.IPAddressHelper.GetClientIPAddress();
            var userAgent = Security.UserAgentHelper.GetUserAgent();

            var result = Database.ExecuteStoredProcedure("ValidateUserTwoFactorToken", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("Token", token),
                new SqlParameter("TwoFactorTokenPurposeID", (int)twoFactorTokenPurpose),
                new SqlParameter("IPAddress", ipAddress),
                new SqlParameter("UserAgent", userAgent.RawValue),
                new SqlParameter("ValidateIPAddress", validateIPAddress),
                new SqlParameter("ValidateUserAgent", validateUserAgent)
            });

            if (result.Rows.Count > 0)
            {
                return (bool)result.Rows[0]["Validated"];
            }
            return false;
        }

        public static string GetAuthenticatorAppDescription(int authProviderId)
        {
            switch (authProviderId)
            {
                case 1:
                    return "Google Authenticator";
                case 2:
                    return "Microsoft Authenticator";
                default:
                    return "Other (Unspecified)";
            }
        }

        public static void LogActivity(string userName, string activityType, string details)
        {
            LogActivtyCommon(userName, null, activityType, details);
        }

        public static void LogActivity(int userID, string activityType, string details)
        {
            LogActivtyCommon(null, userID, activityType, details);
        }

        private static void UpdateUserTwoFactorStatus(int userID, bool enabled, string secretKey, int? authProvider)
        {
            Database.ExecuteStoredProcedure("UpdateUserTwoFactorStatus", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("Enabled", enabled),
                new SqlParameter("SecretKey", secretKey),
                new SqlParameter("AuthProvider", authProvider)
            });
        }

        private static void LogActivtyCommon(string userName, int? userID, string activityType, string details)
        {
            if (string.IsNullOrEmpty(userName) && userID != null)
            {
                userName = null;
            }

            try
            {
                Database.ExecuteStoredProcedure("Insert2FAActivityLog", new SqlParameter[]
                {
                    new SqlParameter("UserName", userName),
                    new SqlParameter("Activity", activityType),
                    new SqlParameter("Details", details),
                    new SqlParameter("UserID", userID),
                });
            }
            catch (Exception ex)
            {
                // log errors and don't throw up the call stack; we don't want the user to see an error just because it can't be logged.
                Logger.LogException(ex, "Unable to insert into 2FA Activity Log", $"User Name: {userName}, User ID: {userID}, Activity: {activityType}, Details: {details}", 1, 0, 0);
            }
        }

        //public static string GenerateBackupCodes(string userName)
        //{
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("GenerateBackupCodes", connection))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@UserName", userName);
        //            SqlParameter outputParam = new SqlParameter("@BackupCodes", SqlDbType.VarChar, 500);
        //            outputParam.Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add(outputParam);

        //            try
        //            {
        //                connection.Open();
        //                cmd.ExecuteNonQuery();
        //                return outputParam.Value.ToString();
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"Error in GenerateBackupCodes: {ex.Message}");
        //                throw;
        //            }
        //        }
        //    }
        //}

        //private void GenerateBackupCodes(string username)
        //{

        //    var backupCodes = Enumerable.Range(0, 10).Select(_ => Guid.NewGuid().ToString("N").Substring(0, 8)).ToList();
        //    string backupCodesString = string.Join(",", backupCodes);

        //    norco_db.GenerateBackupCodes(username, GlobalUtil.Encrypt2FAKey(backupCodesString));

        //    lblBackupCodes.Text = string.Join("<br />", backupCodes);
        //    lblBackupCodes.Visible = true;
        //}

        //public static bool ValidateAndUseBackupCode(int userId, string backupCode)
        //{
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("ValidateAndUseBackupCode", connection))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@UserID", userId);
        //            cmd.Parameters.AddWithValue("@BackupCode", backupCode);
        //            SqlParameter outputParam = new SqlParameter("@IsValid", SqlDbType.Bit);
        //            outputParam.Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add(outputParam);

        //            try
        //            {
        //                connection.Open();
        //                cmd.ExecuteNonQuery();
        //                return (bool)outputParam.Value;
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"Error in ValidateAndUseBackupCode: {ex.Message}");
        //                throw;
        //            }
        //        }
        //    }
        //}

        //public static string InitiateAccountRecovery(int userId)
        //{
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("InitiateAccountRecovery", connection))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@UserID", userId);
        //            SqlParameter outputParam = new SqlParameter("@RecoveryToken", SqlDbType.VarChar, 100);
        //            outputParam.Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add(outputParam);

        //            try
        //            {
        //                connection.Open();
        //                cmd.ExecuteNonQuery();
        //                return outputParam.Value.ToString();
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"Error in InitiateAccountRecovery: {ex.Message}");
        //                throw;
        //            }
        //        }
        //    }
        //}

        //public static bool ValidateRecoveryToken(int userId, string recoveryToken)
        //{
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("ValidateRecoveryToken", connection))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@UserID", userId);
        //            cmd.Parameters.AddWithValue("@RecoveryToken", recoveryToken);
        //            SqlParameter outputParam = new SqlParameter("@IsValid", SqlDbType.Bit);
        //            outputParam.Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add(outputParam);

        //            try
        //            {
        //                connection.Open();
        //                cmd.ExecuteNonQuery();
        //                return (bool)outputParam.Value;
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"Error in ValidateRecoveryToken: {ex.Message}");
        //                throw;
        //            }
        //        }
        //    }
        //}

        //public static bool DisableTwoFactorAuthentication(int userId)
        //{
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("DisableTwoFactorAuthentication", connection))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@UserID", userId);

        //            try
        //            {
        //                connection.Open();
        //                int result = cmd.ExecuteNonQuery();
        //                return result > 0;
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"Error in DisableTwoFactorAuthentication: {ex.Message}");
        //                throw;
        //            }
        //        }
        //    }
        //}


    }
}