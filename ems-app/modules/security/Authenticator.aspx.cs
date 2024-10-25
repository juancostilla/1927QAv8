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

        protected string UserName
        {
            get
            {
                return Session["UserName"].ToString();
            }
        }
        
        protected int AuthenticatorAppId
        {
            get
            {
                if (int.TryParse(Request.QueryString["app"], out int appId))
                {
                    return appId;
                }
                return 0;
            }
        }

        protected string AuthenticatorApp
        {
            get
            {
                switch (AuthenticatorAppId)
                {
                    case 1:
                        return "Google Authenticator";
                    case 2:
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
                    string secretKey = TwoFactorAuthentication.GenerateSecretKey(); // Generate a new key for demonstration
                    string qrCodeImageUrl = TwoFactorAuthentication.GenerateQrCode(UserName, secretKey);
                    imgQrCode.ImageUrl = qrCodeImageUrl;
                    ViewState["SecretKey"] = secretKey;
                    lblManualSetupCode.Text = secretKey;
                    lblAccountName.Text = UserName;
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

            if (TwoFactorAuthentication.VerifyTwoFactorCode(secretKey, totpCode))
            {
                //User Information
                UserData userData = Controllers.User.GetUserDataByUserName(UserName, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                if (userData != null)
                {
                    Session["TempUserData"] = userData;
                    SessionManager.InitializeUserSession(userData);
                }

                Controllers.User.UpdateUserTwoFactorStatus(UserName, true, TwoFactorAuthentication.Encrypt(secretKey), DateTime.Now, AuthenticatorAppId);
                Logger.Log2FAActivity(UserName, "2FA Setup", "Two-Factor Authentication set up successfully");
                //GenerateBackupCodes(Session["UserName"].ToString());
                if (Session["Regenerate"] != null)
                {
                    Response.Redirect("~/modules/security/Profile.aspx");
                }
                Logger.LogException(null, String.Format("The User {0} has been logged into the System succesfully. ", UserName), "Login succesfully. " + Logger.GetStandardErrorMessageEnding().ToString(), 2, 0, Convert.ToInt32(Session["UserID"]), null);

                if ((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"])
                {
                    FormsAuthentication.SetAuthCookie(UserName, false);
                    Response.Redirect("~/modules/dashboard/SuperUser.aspx");
                }
                else
                {
                    FormsAuthentication.RedirectFromLoginPage(UserName, false);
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