using ems_app.Common.infrastructure;
using OtpNet;
using QRCoder;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;

namespace ems_app.Controllers
{
    public class TwoFactorAuthentication
    {
        private static string _encryptionKey;
        
        public enum TwoFactorTokenPurpose
        {
            RememberThisDevice = 1,
            OneTimePasscode = 2,
        }

        public enum TwoFactorAuthenticationMethod
        {
            AuthenticatorApp = 1,
            Email = 2,
        }

        private static string EncryptionKey
        {
            get
            {
                if (string.IsNullOrEmpty(_encryptionKey))
                {
                    _encryptionKey = ConfigurationManager.AppSettings["2FAEncryptionKey"];
                }
                return _encryptionKey;
            }
        }

        public static bool VerifyTotpCode(string secretKey, string totpCode)
        {
            var otp = new Totp(Base32Encoding.ToBytes(secretKey));
            var result = otp.VerifyTotp(totpCode, out _, new VerificationWindow(1, 1));
            return result;
        }

        public static bool VerifyOneTimePasscode(int userID, string passcode)
        {
            passcode = EncryptTwoFactorValue(passcode);
            var result = ValidateUserTwoFactorToken(userID, passcode, TwoFactorTokenPurpose.OneTimePasscode, false, false, true);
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

        public static void ActivateTwoFactorForMethodAuthenticatorApp(int userID, string secretKey)
        {
            UpdateUserTwoFactorStatus(userID, true, TwoFactorAuthenticationMethod.AuthenticatorApp, EncryptTwoFactorValue(secretKey));
            LogActivity(userID, "2FA Activation", "Two-factor authentication activated for method Authenticator App");
        }

        public static void ActivateTwoFactorForMethodEmail(int userID)
        {
            UpdateUserTwoFactorStatus(userID, true, TwoFactorAuthenticationMethod.Email, null);
            LogActivity(userID, "2FA Activation", "Two-factor authentication activated for method Email");
        }

        public static void DeactivateTwoFactor(int userID)
        {
            UpdateUserTwoFactorStatus(userID, false, null, null);
            LogActivity(userID, "2FA Deactivation", "Two-factor authentication reset");
        }

        public static bool SendOneTimePasscodeEmail(int userID, string passcode)
        {
            var user = User.GetUserDataById(userID);

            var sbBody = new StringBuilder();
            var loginUrl = Setting.GetLoginUrl();
            sbBody.Append($"Dear {user.FirstName},<br/><br/>");
            sbBody.Append($"<p>Here is your one-time passcode for MAP. Please return to the application and enter the code.</p>");
            sbBody.Append("<p>This code will expire in 10 minutes.</p>");
            sbBody.Append("<p>If you did not request this code, please contact support immediately.</p>");
            sbBody.Append($"<p>Your one-time passcode is: <strong>{passcode}</strong></p>");

            var _subject = "Two-Factor Authentication One-Time Passcode";
            var _body = sbBody.ToString();
            var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
            var _to = user.Email;
            var _cc = _from;
            var _isBodyHtml = true;
            if (GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml))
            {
                //userMessage = "Recovery instructions have been sent to your email.";
                LogActivity(userID, "2FA One-Time Passcode", $"One-time passcode sent to {user.Email}");
                return true;
            }
            else
            {
                //userMessage = "An error occurred while sending the email. Please try again or contact support.";
                return false;
            }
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
                var _cc = _from;
                var _isBodyHtml = true;
                if (GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml))
                {
                    userMessage = "Recovery instructions have been sent to your email.";
                    LogActivity(userName, "2FA Recovery Email", $"Recovery email sent to {email}");
                    return true;
                }
                else
                {
                    userMessage = "An error occurred while sending the email. Please try again or contact support.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                userMessage = "An error occurred while sending the email. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, $"User Name: {userName}, Email: {email}", 1, 0, 0);
                //LogActivity(userName, "2FA Recovery Email", "Unable to send recovery email. Exception: " + userMessage);
                return false;
            }
        }

        public static string CreateRememberThisDeviceToken(int userID)
        {
            var token = Security.GenerateSecureToken();
            StoreUserTwoFactorToken(userID, 30, null, TwoFactorTokenPurpose.RememberThisDevice, token);
            return token;
        }

        public static string CreateOneTimePasscode(int userID)
        {
            var passcode = Security.GenerateRandomNumber(6);
            StoreUserTwoFactorToken(userID, null, 10, TwoFactorTokenPurpose.OneTimePasscode, EncryptTwoFactorValue(passcode));
            return passcode;
        }

        public static string GetRememberThisDeviceCookieName(int userID)
        {
            var sbCookieName = new StringBuilder();
            sbCookieName.Append($"TwoFactorRememberThisDeviceToken-{userID}");
            var testEnvironmentName = GlobalUtil.ReadSetting("TestEnvironmentDescription");
            if (!string.IsNullOrEmpty(testEnvironmentName))
            {
                sbCookieName.Append($"-{testEnvironmentName}");
            }
            // url encode the cookie name so it can be stored in the browser
            var cookieName = HttpUtility.UrlEncode(sbCookieName.ToString());
            return cookieName;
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

            bool validated = false;
            if (result.Rows.Count > 0)
            {
                validated = (bool)result.Rows[0]["Validated"];
            }

            return validated;
        }

        public static void LogActivity(string userName, string activityType, string details)
        {
            LogActivtyCommon(userName, null, activityType, details);
        }

        public static void LogActivity(int userID, string activityType, string details)
        {
            LogActivtyCommon(null, userID, activityType, details);
        }

        private static void UpdateUserTwoFactorStatus(int userID, bool enabled, TwoFactorAuthenticationMethod? twoFactorAuthenticationMethod, string secretKey)
        {
            Database.ExecuteStoredProcedure("UpdateUserTwoFactorStatus", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("Enabled", enabled),
                new SqlParameter("TwoFactorAuthenticationMethodID", (int?)twoFactorAuthenticationMethod),
                new SqlParameter("SecretKey", secretKey)
            });
        }

        private static void StoreUserTwoFactorToken(int userID, int? expirationNumberOfDays, int? expirationNumberOfMinutes, TwoFactorTokenPurpose twoFactorTokenPurpose, string token)
        {
            var ipAddress = Security.IPAddressHelper.GetClientIPAddress();
            var userAgent = Security.UserAgentHelper.GetUserAgent();

            if (expirationNumberOfDays != null || expirationNumberOfMinutes != null)
            {
                expirationNumberOfMinutes = expirationNumberOfMinutes ?? 0 + (expirationNumberOfDays ?? 0 * 1440);
            }

            Database.ExecuteStoredProcedure("AddUserTwoFactorToken", new SqlParameter[]
            {
                new SqlParameter("UserID", userID),
                new SqlParameter("Token", token),
                new SqlParameter("ExpirationNumberOfMinutes", expirationNumberOfMinutes),
                new SqlParameter("TwoFactorTokenPurposeID", (int)twoFactorTokenPurpose),
                new SqlParameter("IPAddress", ipAddress),
                new SqlParameter("UserAgent", userAgent.RawValue)
            });

            LogActivity(userID, "2FA Token Creation", $"Token created for {twoFactorTokenPurpose}");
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
    }
}