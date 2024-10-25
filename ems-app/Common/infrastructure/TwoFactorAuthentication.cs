using OtpNet;
using QRCoder;
using System;
using System.Configuration;
using System.Drawing;
using System.IO;

namespace ems_app.Common.infrastructure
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
            string base32Secret = OtpNet.Base32Encoding.ToString(secretKey);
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
    }
}