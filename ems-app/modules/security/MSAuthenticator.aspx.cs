using System;
using System.Web.Security;
using ems_app.Common.infrastructure;
using OtpNet;
using QRCoder;
using System.Drawing;
using System.IO;
using ems_app.Controllers;
using System.Linq;
using System.Net.PeerToPeer;
using System.Web.UI;
using static ems_app.Controllers.User;

namespace ems_app.modules.users
{
    public partial class MSAuthenticator : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        String AuthenticationCode
        {
            get
            {
                if (ViewState["AuthenticationCode"] != null)
                    return ViewState["AuthenticationCode"].ToString().Trim();
                return String.Empty;
            }
            set
            {
                ViewState["AuthenticationCode"] = value.Trim();
            }
        }

        String AuthenticationTitle
        {
            get;
            set;
        }


        String AuthenticationBarCodeImage
        {
            get;
            set;
        }

        String AuthenticationManualCode
        {
            get;
            set;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
                if (!IsPostBack)
                {
                    if (Session["UserName"] != null)
                    {
                        lblResult.Text = String.Empty;
                        lblResult.Visible = false;
                        AuthenticationTitle = Session["UserName"].ToString();
                        string secretKey = GenerateSecretKey(); // Generate a new key for demonstration
                        string qrCodeImageUrl = GenerateQrCode(Session["UserName"].ToString(), secretKey);
                        imgQrCode.ImageUrl = qrCodeImageUrl;
                        ViewState["SecretKey"] = secretKey;
                        lblManualSetupCode.Text = secretKey;
                        lblAccountName.Text = AuthenticationTitle;
                    } else {
                        Response.Redirect("~/modules/security/Login.aspx");
                    }
                }
        }

        private string GenerateSecretKey()
        {
            byte[] secretKey = KeyGeneration.GenerateRandomKey(20);
            string base32Secret = OtpNet.Base32Encoding.ToString(secretKey);
            return base32Secret;
        }

        private string GenerateQrCode(string username, string secretKey)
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

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string totpCode = rtbVerifictionCode.Text;
            string secretKey = ViewState["SecretKey"] as string; // Retrieve the secret key from ViewState

            if (ValidateTotp(totpCode, secretKey))
            {
                //User Information
                UserData userData = Controllers.User.GetUserDataByUserName(Session["UserName"].ToString(), Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                if (userData != null)
                {
                    Session["TempUserData"] = userData;
                    SessionManager.InitializeUserSession(userData);
                }

                Controllers.User.UpdateUserTwoFactorStatus(Session["UserName"].ToString(), true, GlobalUtil.Encrypt2FAKey(totpCode), DateTime.Now, 2);
                Logger.Log2FAActivity(Session["UserName"].ToString(), "2FA Setup", "Two-Factor Authentication set up successfully");
                //GenerateBackupCodes(Session["UserName"].ToString());
                if (Session["Regenerate"] != null)
                {
                    Response.Redirect("~/modules/security/Profile.aspx");
                }
                Logger.LogException(null, String.Format("The User {0} has been logged into the System succesfully. ", AuthenticationTitle), "Login succesfully. " + Logger.GetStandardErrorMessageEnding().ToString(), 2, 0, Convert.ToInt32(Session["UserID"]), null);

                if ((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"])
                {
                    FormsAuthentication.SetAuthCookie(Session["UserName"].ToString(), false);
                    Response.Redirect("~/modules/dashboard/SuperUser.aspx");
                }
                else
                {
                    FormsAuthentication.RedirectFromLoginPage(Session["UserName"].ToString(), false);
                }
            }
            else
            {
                lblResult.Visible = true;
                lblResult.Text = "Invalid Code.";
                ScriptManager.RegisterStartupScript(this, GetType(), "fadeOut", "showAndFadeOutResultLabel();", true);
            }
        }

        private bool ValidateTotp(string totpCode, string secretKey)
        {
            byte[] secretBytes = OtpNet.Base32Encoding.ToBytes(secretKey);
            Totp totp = new Totp(secretBytes);
            return totp.VerifyTotp(totpCode, out long timeStepMatched, new VerificationWindow(2, 2));
        }

        //private void GenerateBackupCodes(string username)
        //{

        //    var backupCodes = Enumerable.Range(0, 10).Select(_ => Guid.NewGuid().ToString("N").Substring(0, 8)).ToList();
        //    string backupCodesString = string.Join(",", backupCodes);

        //    norco_db.GenerateBackupCodes(username, GlobalUtil.Encrypt2FAKey(backupCodesString));

        //    lblBackupCodes.Text = string.Join("<br />", backupCodes);
        //    lblBackupCodes.Visible = true;
        //}


    }
}