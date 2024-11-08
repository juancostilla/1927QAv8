using ems_app.Controllers;
using System;
using static ems_app.Controllers.User;

namespace ems_app.modules.users
{
    public partial class SetupTwoFactor : System.Web.UI.Page
    {

        NORCODataContext norco_db = new NORCODataContext();
        protected string SecretKey { get; set; }
        protected string QrCodeUrl { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserName"] == null)
                {
                    Response.Redirect("~/modules/security/Login.aspx", false);
                    return;
                }
            }
        }

        protected void rblTwoFactorAuthenticationMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var userData = (UserData)Session["TempUserData"];
                if (userData == null)
                {
                    // TODO: display message
                }

                if (rblTwoFactorAuthenticationMethod.SelectedValue == "1")
                {
                    TwoFactorAuthentication.ActivateTwoFactorForMethodEmail(userData.UserID);
                    var passcode = TwoFactorAuthentication.CreateOneTimePasscode(userData.UserID);
                    var success = TwoFactorAuthentication.SendOneTimePasscodeEmail(userData.UserID, passcode);
                    if (success)
                    {
                        // get the temp user data again to account for updates to the user's account
                        Session["TempUserData"] = Controllers.User.GetUserDataById(userData.UserID);
                        Response.Redirect("~/modules/security/TwoFactorVerify.aspx", false);
                    }
                    else
                    {
                        // TODO: display message
                    }
                }
                else if (rblTwoFactorAuthenticationMethod.SelectedValue == "2")
                {
                    Response.Redirect("~/modules/security/Authenticator.aspx", false);
                }
            }
            catch (Exception ex)
            {
                // TODO: log and display message
                throw;
            }
        }
    }
}