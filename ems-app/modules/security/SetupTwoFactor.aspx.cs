using ems_app.Controllers;
using System;
using static ems_app.Controllers.User;
using System.Web;

namespace ems_app.modules.users
{
    public partial class SetupTwoFactor : System.Web.UI.Page
    {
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

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }
        protected void rbTwoFactorAuthenticationMethodEmail_Click(object sender, EventArgs e)
        {
            try
            {
                var userData = (UserData)Session["TempUserData"];
                TwoFactorAuthentication.ActivateTwoFactorForMethodEmail(userData.UserID);
                // retrieve user data again after activating two-factor
                Session["TempUserData"] = Controllers.User.GetUserDataById(userData.UserID);
                Response.Redirect("~/modules/security/TwoFactorVerify.aspx", false);
            }
            catch (Exception ex)
            {
                // TODO: log and display message
                throw;
            }
        }

        protected void rbTwoFactorAuthenticationMethodApp_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/modules/security/Authenticator.aspx", false);
        }
    }
}