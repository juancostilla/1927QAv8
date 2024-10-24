using System;
using System.Web.Security;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System.Web.UI;
using static ems_app.Controllers.User;

namespace ems_app.modules.users
{
    public partial class Authenticator : System.Web.UI.Page
    {

        NORCODataContext norco_db = new NORCODataContext();
        protected string AuthenticationCode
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

        protected string AuthenticationTitle
        {
            get;
            set;
        }
        

        protected string AuthenticatorApp
        {
            get
            {
                switch (Request.QueryString["app"])
                {
                    case "1":
                        return "Google Authenticator";
                    case "2":
                        return "Microsoft Authenticator";
                    default:
                        return "your preferred Authenticator App";
                }
            }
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
                    string secretKey = TwoFactorAuthentication.GenerateSecretKey(); // Generate a new key for demonstration
                    string qrCodeImageUrl = TwoFactorAuthentication.GenerateQrCode(AuthenticationTitle, secretKey);
                    imgQrCode.ImageUrl = qrCodeImageUrl;
                    ViewState["SecretKey"] = secretKey;
                    lblManualSetupCode.Text = secretKey;
                    lblAccountName.Text = AuthenticationTitle;
                }
                else
                {
                    Response.Redirect("~/modules/security/Login.aspx");
                }
            }
        }

        protected void rbVerify_Click(object sender, EventArgs e)
        {
            string totpCode = rtbVerifictionCode.Text;
            string secretKey = ViewState["SecretKey"] as string; // Retrieve the secret key from ViewState

            if (TwoFactorAuthentication.ValidateTotp(totpCode, secretKey))
            {
                //User Information
                UserData userData = Controllers.User.GetUserDataByUserName(Session["UserName"].ToString(), Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                if (userData != null)
                {
                    Session["TempUserData"] = userData;
                    SessionManager.InitializeUserSession(userData);
                }

                Controllers.User.UpdateUserTwoFactorStatus(Session["UserName"].ToString(), true, GlobalUtil.Encrypt(secretKey, TwoFactorAuthentication.EncryptionKey), DateTime.Now, 2);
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