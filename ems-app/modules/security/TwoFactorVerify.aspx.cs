using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Web;
using System.Web.Security;
using System.Web.UI.WebControls;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using static ems_app.Controllers.User;

namespace ems_app.modules.users
{
    public partial class TwoFactorVerify: System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserName"] == null || Session["TempUserData"] == null)
                {
                    Response.Redirect("~/modules/security/Login.aspx");
                    return;
                }

                var userData = (UserData)Session["TempUserData"];

                try
                {
                    lblPartiallyObscuredEmailAddress.Text = TwoFactorAuthentication.GetPartiallyObscuredEmailAddress(userData.Email);

                    if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.AccountRecovery)
                    {
                        pnlRememberThisDevice.Visible = false;
                        pnlLostAuthenticatorDevice.Visible = false;
                    }

                    if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.Email)
                    {
                        pnlLostAuthenticatorDevice.Visible = false;
                        var passcode = TwoFactorAuthentication.CreateOneTimePasscode(userData.UserID);
                        var success = TwoFactorAuthentication.SendOneTimePasscodeEmail(userData.UserID, passcode);
                        if (!success)
                        {
                            lblError.Text = "We were unable to send the authentication email. Please try again or contact support.";
                            lblError.Visible = true;
                            return;
                        }

                        lblInstructions.Text = $"We've sent a code to {TwoFactorAuthentication.GetPartiallyObscuredEmailAddress(userData.Email)}. Please enter the one-time passcode.";
                    }
                    else if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.AccountRecovery)
                    {
                        lblInstructions.Text = $"Enter the one-time passcode from your recovery email.";
                        lbResendRecoveryEmail.Visible = true;
                    }
                    else
                    {
                        lblInstructions.Text = "Enter the code from your authenticator app.";
                    }

                    if (Request.QueryString["profilerecovery"] == "1")
                    {
                        RecoveryWindow.VisibleOnPageLoad = true;
                    }
                }
                catch (Exception ex)
                {
                    var userMessage = "2FA.An error occurred loading the page. " + Logger.GetStandardErrorMessageEnding();
                    Logger.LogException(ex, userMessage, null, 1, 0, userData.UserID);
                    lblError.Text = userMessage;
                    lblError.Visible = true;
                }
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["TempUserData"] != null)
                {
                    var userData = Session["TempUserData"] as UserData;
                    if (userData != null)
                    {
                        bool validated = false;
                        if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.AuthenticatorApp)
                        {
                            string secretKey = TwoFactorAuthentication.DecryptTwoFactorValue(userData.TwoFactorSecretKey);
                            validated = TwoFactorAuthentication.VerifyTotpCode(secretKey, rtbVerifictionCode.Text);
                        }
                        else if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.Email)
                        {
                            validated = TwoFactorAuthentication.VerifyOneTimePasscode(userData.UserID, rtbVerifictionCode.Text);
                        }
                        else if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.AccountRecovery)
                        {
                            validated = TwoFactorAuthentication.VerifyRecoveryOneTimePasscode(userData.UserID, rtbVerifictionCode.Text);
                        }

                        if (validated)
                        {
                            if (chkRememberThisDevice.Checked)
                            {
                                StoreUserTwoFactorCookie(userData);
                            }

                            if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.AccountRecovery)
                            {
                                Response.Redirect("~/modules/security/SetupTwoFactor.aspx", false);
                            }
                            else
                            {
                                CompleteLogin(userData);
                            }
                        }
                        else
                        {
                            lblResult.Visible = true;
                            lblResult.Text = "Invalid code. Please try again.";
                            Logger.LogException(null,
                                                $"The user {Session["UserName"].ToString()} entered a 2FA Invalid code.",
                                                null,
                                                1,
                                                0,
                                                0,
                                                null);
                        }
                    }
                }
                else
                {
                    lblResult.Visible = true;
                    lblResult.Text = "We were unable to verify your account. Please return to the login page and log in again.";

                    Logger.LogException(null,
                                             $"2FA. We were unable to verify the account of the user {Session["UserName"].ToString()}.",
                                             null,
                                             1,
                                             0,
                                             0,
                                             null);
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"2FA.An error occurred while verifying the two-factor authentication code for the user {Session["UserName"].ToString()}. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, null, 1, 0, 0);
                lblResult.Visible = true;
                lblResult.Text = userMessage;
            }
        }

        private void StoreUserTwoFactorCookie(UserData userData)
        {
            if (userData != null)
            {
                const int expirationNumberOfDays = 30;
                // create a token and store it in the database
                var token = TwoFactorAuthentication.CreateRememberThisDeviceToken(userData.UserID);

                // determine whether the cookie should be secure
                bool isSecure = Request.IsSecureConnection;

                // store the token in a cookie with recommended security settings
                var expirationDate = DateTime.Now.AddDays(expirationNumberOfDays);
                Security.CookieHelper.SetCookie(TwoFactorAuthentication.GetRememberThisDeviceCookieName(userData.UserID), token, expirationDate, 
                    httpOnly:true, secure:isSecure, sameSite:Security.CookieHelper.SameSiteMode.Strict);

                userData.TwoFactorRememberThisDevice = true;
                Controllers.User.UpdateUser(userData);
            }
        }

        private void CompleteLogin(UserData userData)
        {
            try
            {
                if (Session["TempUserData"] != null && userData.AcceptedTOS)
                {
                    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("UPDATE TBLUsers SET AcceptedTOS = @AcceptedTOS WHERE UserID = @UserID", connection))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("@UserID", userData.UserID);
                            cmd.Parameters.AddWithValue("@AcceptedTOS", 0);

                            try
                            {
                                connection.Open();
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error in updating user flag to 0: {ex.Message}");
                                throw;
                            }
                        }
                    }
                    userData.AcceptedTOS = false;
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"TOS.An error occurred while accepting the TOS for the user {Session["UserName"].ToString()}. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, null, 1, 0, 0);
            }
            Response.Redirect("~/modules/security/TOS.aspx", false);
        }

        protected void rbSendRecoveryEmail_Click(object sender, EventArgs e)
        {
            var userData = Session["TempUserData"] as UserData;
            if (userData == null)
            {
                lblRecoveryResult.Text = "Your session has timed out. Please log in again.";
                lblRecoveryResult.CssClass = "text-danger";
                return;
            }

            try
            {
                // deactivate two-factor authentication so the user can enroll again
                TwoFactorAuthentication.DeactivateTwoFactor(userData.UserID);

                // send the recovery email
                bool emailSent = TwoFactorAuthentication.SendRecoveryEmail(userData.UserID);

                if (emailSent)
                {
                    // reload the page to show the recovery code input
                    Session["TempUserData"] = Controllers.User.GetUserDataById(userData.UserID);
                    Response.Redirect("TwoFactorVerify.aspx", false);
                }
                else
                {
                    lblRecoveryResult.Text = "An error occurred while sending the recovery email. Please try again or contact support.";
                    lblRecoveryResult.CssClass = "text-danger";
                    lblRecoveryResult.Visible = true;
                    RecoveryWindow.VisibleOnPageLoad = true;
                }
            }
            catch (Exception ex)
            {
                var userMessage = "An error occurred while sending the recovery email. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, $"User email: {userData.Email}", 1, 0, userData.UserID);
                lblRecoveryResult.Text = userMessage;
                lblRecoveryResult.CssClass = "text-danger";
                lblRecoveryResult.Visible = true;
                RecoveryWindow.VisibleOnPageLoad = true;
            }
        }

        protected void rbCloseWindow_Click(object sender, EventArgs e)
        {
            RecoveryWindow.Visible = false;
            Response.Redirect("~/modules/security/Login.aspx", false);
        }

        
    }
}