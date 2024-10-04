using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.Security;
using ems_app.Common.infrastructure;
using Google.Authenticator;
using ems_app.Controllers;
using System.Linq;
using static ems_app.Controllers.User;

namespace ems_app.modules.users
{
    public partial class Authenticator : System.Web.UI.Page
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
            if (!Page.IsPostBack)
            {
                if (!IsPostBack)
                {
                    if (Session["UserName"] != null)
                    {
                        lblResult.Text = String.Empty;
                        lblResult.Visible = false;
                        AuthenticationTitle = Session["UserName"].ToString();
                        GenerateTwoFactorAuthentication();
                        imgQrCode.ImageUrl = AuthenticationBarCodeImage;
                        lblManualSetupCode.Text = AuthenticationManualCode;
                        lblAccountName.Text = AuthenticationTitle;
                    }
                    else
                    {
                        Response.Redirect("~/modules/security/Login.aspx");
                    }
                }

            }
        }
        public Boolean ValidateTwoFactorPIN(String pin)
        {
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            return tfa.ValidateTwoFactorPIN(AuthenticationCode, pin);
        }
        protected void btnValidate_Click(object sender, EventArgs e)
        {
            String pin = rtbVerifictionCode.Text.Trim();
            Boolean status = ValidateTwoFactorPIN(pin);
            if (status)
            {
                //User Information
                UserData userData = Controllers.User.GetUserDataByUserName(Session["UserName"].ToString(), Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                if (userData != null)
                {
                    Session["TempUserData"] = userData;
                    SessionManager.InitializeUserSession(userData);
                }

                Controllers.User.UpdateUserTwoFactorStatus(Session["UserName"].ToString(), true, GlobalUtil.Encrypt2FAKey(pin), DateTime.Now, 1);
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
        public Boolean GenerateTwoFactorAuthentication()
        {
            Guid guid = Guid.NewGuid();
            String uniqueUserKey = Convert.ToString(guid).Replace("-", "").Substring(0, 10);
            AuthenticationCode = uniqueUserKey;

            Dictionary<String, String> result = new Dictionary<String, String>();
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            var setupInfo = tfa.GenerateSetupCode("MAP", AuthenticationTitle, AuthenticationCode, false, 10);
            if (setupInfo != null)
            {
                AuthenticationBarCodeImage = setupInfo.QrCodeSetupImageUrl;
                AuthenticationManualCode = setupInfo.ManualEntryKey;
                return true;
            }
            return false;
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