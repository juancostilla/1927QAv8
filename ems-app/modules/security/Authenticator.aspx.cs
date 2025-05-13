using System;
using System.Web.Security;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System.Web.UI;
using static ems_app.Controllers.User;
using System.Web;
using System.Diagnostics;

namespace ems_app.modules.users
{
    public partial class Authenticator : System.Web.UI.Page
    {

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

            if (TwoFactorAuthentication.VerifyTotpCode(secretKey, totpCode))
            {
                UserData userData = Controllers.User.GetUserDataByUserName(UserName, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                if (userData != null)
                {
                    TwoFactorAuthentication.ActivateTwoFactorForMethodAuthenticatorApp(userData.UserID, secretKey);
                    CompleteLogin(userData);
                }
            }
            else
            {
                lblResult.Visible = true;
                lblResult.Text = "Invalid Code.";
                ScriptManager.RegisterStartupScript(this, GetType(), "fadeOut", "showAndFadeOutResultLabel();", true);
            }
        }

        private void CompleteLogin(UserData userData)
        {
            // Check for TOS Flag
            if (userData.AcceptedTOS == false)
            {
                Session["TempUserData"] = userData;
                FormsAuthentication.RedirectFromLoginPage(userData.UserName, false);
                Response.Redirect("~/modules/security/tos.aspx", false);
            }
            else
            {
                SessionManager.InitializeUserSession(userData);
                Logger.LogException(null, String.Format("The User {0} has been logged into the System successfully. ", userData.UserName), "Login successfully. " + Logger.GetStandardErrorMessageEnding().ToString(), 2, 0, Convert.ToInt32(Session["UserID"]), null);
                Session["TempUserData"] = null;

                if ((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"])
                {
                    FormsAuthentication.SetAuthCookie(Session["UserName"].ToString(), false);
                    Response.Redirect("~/modules/dashboard/SuperUser.aspx", false);
                }
                else
                {
                    FormsAuthentication.RedirectFromLoginPage(Session["UserName"].ToString(), false);
                }
            }
            
        }
    }
}