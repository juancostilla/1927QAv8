using ems_app.Common.infrastructure;
using System;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls;
using ems_app.Controllers;

namespace ems_app.modules.security
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();

        private const int _menuID = 16;
        private bool _newUserToken = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TokenStatus"] != null && (bool)Session["TokenStatus"] == true)
            {
                _newUserToken = true;
            }

            if (!IsPostBack)
            {
                if (_newUserToken)
                {
                    var pnlCurrentPassword = (Panel)ChangePassword1.ChangePasswordTemplateContainer.FindControl("pnlCurrentPassword");
                    pnlCurrentPassword.Visible = false;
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
        protected void ChangePassword1_ChangingPassword(object sender, LoginCancelEventArgs e)
        {
            var userData = norco_db.GetUserDataByUserName(Session["UserName"].ToString(), Convert.ToInt32(GlobalUtil.ReadSetting("AppID"))).FirstOrDefault();
            if (userData == null)
            {
                Response.Redirect("~/modules/security/Login.aspx");
                return;
            }

            // ensure that existing password is not the same as the new password
            if (_newUserToken || !ChangePassword1.CurrentPassword.Equals(ChangePassword1.NewPassword, StringComparison.CurrentCultureIgnoreCase))
            {
                string currPass = "";
                if (_newUserToken)
                {
                    currPass = userData.Password;
                }
                else
                {
                    currPass = GlobalUtil.Encrypt(ChangePassword1.CurrentPassword);
                }

                var checkUser = 0;
                var updatePwdResult = norco_db.UpdatePassword(userData.UserName, GlobalUtil.Encrypt(ChangePassword1.NewPassword), currPass).FirstOrDefault();
                if (updatePwdResult != null)
                {
                    checkUser = Convert.ToInt32(updatePwdResult.CheckUser);
                }

                Logger.LogException(null,
                    "User Data update by email",
                    "Old Password: " + GlobalUtil.Decrypt(currPass) + ", New Password: " + ChangePassword1.NewPassword + (checkUser == 1 ? " (Success)" : " (Failure)"),
                    7,
                    _menuID,
                    userData.UserID,
                    null);

                if (checkUser == 1)
                {
                    if (_newUserToken)
                    {
                        Response.Redirect("~/modules/security/Login.aspx");
                        return;
                    }
                    else
                    {
                        Session["ChangedPassword"] = true;
                        if (userData.SuperUser || userData.DistrictAdministrator)
                        {
                            FormsAuthentication.SetAuthCookie(userData.UserName, false);
                            Response.Redirect("~/modules/dashboard/SuperUser.aspx");
                        }
                        else
                        {
                            FormsAuthentication.RedirectFromLoginPage(userData.UserName, false);
                        }
                    }
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = Resources.Messages.PasswordMismatch;
                }
            }
            else
            {
                lblMessage.CssClass = "alert-danger";
                lblMessage.Text = Resources.Messages.PasswordEquals;
            }

            e.Cancel = true;
        }

        protected void ChangePassword1_CancelButtonClick(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();

            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie1);

            SessionStateSection sessionStateSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            HttpCookie cookie2 = new HttpCookie(sessionStateSection.CookieName, "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie2);

            FormsAuthentication.RedirectToLoginPage();
        }
    }
}