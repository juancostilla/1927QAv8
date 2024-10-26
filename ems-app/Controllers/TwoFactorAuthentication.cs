using ems_app.Common.infrastructure;
using OtpNet;
using QRCoder;
using System;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Text;

namespace ems_app.Controllers
{
    public class TwoFactorAuthentication
    {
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

        public static string Encrypt(string valueToEncrypt)
        {
            return GlobalUtil.Encrypt(valueToEncrypt, EncryptionKey);
        }

        public static string Decrypt(string valueToDecrypt)
        {
            return GlobalUtil.Decrypt(valueToDecrypt, EncryptionKey);
        }

        public static void DeactivateTwoFactor(string userName)
        {
            User.UpdateUserTwoFactorStatus(userName, false, null, null, null);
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
                sbBody.Append($"<p>Two-factor authentication has been deactivated on your account. You may remove any existing authenticator accounts for MAP ({userName}) from your device.</p>");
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
                userMessage = "An error occurred while sending the email." + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, $"User Name: {userName}, Email: {email}", 1, 0, 0);
                return false;
            }
        }
    }
}