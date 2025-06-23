using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ems_app.Common.infrastructure;
using System.Data;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.IO;
using ems_app.Controllers;
using static ems_app.Controllers.User;
using System.Diagnostics;

namespace ems_app.modules.users
{
    public partial class TOS : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null || Session["TempUserData"] == null)
            {
                Response.Redirect("~/modules/security/Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                var TOSVersionNumber = Setting.GetSetting("TOSVersionNumber");
                var currDir = AppDomain.CurrentDomain.BaseDirectory + @"Common/TOS/";

                if(!Directory.Exists(currDir))
                {
                    Directory.CreateDirectory(currDir);
                }

                try
                {
                    if (!File.Exists(currDir + TOSVersionNumber + ".pdf"))
                    {
                        using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                        {
                            connection.Open();
                            using (SqlCommand cmd = new SqlCommand("SELECT Document FROM TOSVersions WHERE VersionID = @id", connection))
                            {
                                cmd.Parameters.AddWithValue("@id", TOSVersionNumber);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        var filedata = (byte[])reader["Document"];
                                        File.WriteAllBytes(currDir + TOSVersionNumber + ".pdf", filedata);
                                    }
                                    reader.Close();
                                }
                            }
                        }
                    }

                    RadPdfViewer1.PdfjsProcessingSettings.File = @"../../Common/TOS/" + TOSVersionNumber + ".pdf";
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex,
                    $"The Terms of service could not be displayed.",
                    "Login successfully. " + Logger.GetStandardErrorMessageEnding().ToString(),
                    2,
                    0,
                    0,
                    null);
                }
            }
        }

        private void CompleteLogin(UserData userData)
        {
            Session["TempUserData"] = null;
            SessionManager.InitializeUserSession(userData);
            Logger.LogException(null,
                    $"The User {userData.UserName} has been logged into the System successfully.",
                    "Login successfully. " + Logger.GetStandardErrorMessageEnding().ToString(),
                    2,
                    0,
                    userData.UserID,
                    null);

            if (userData.SuperUser || userData.DistrictAdministrator)
            {
                Logger.LogDebug($"Redirecting {userData.UserName} to superuser dashboard");
                FormsAuthentication.SetAuthCookie(userData.UserName, false);
                Response.Redirect("~/modules/dashboard/SuperUser.aspx", false);
            }
            else
            {
                Logger.LogDebug($"Redirecting {userData.UserName} to default dashboard");
                FormsAuthentication.RedirectFromLoginPage(userData.UserName, false);
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            if (Session["TempUserData"] != null && Session["UserName"] != null)
            {
                var userData = Session["TempUserData"] as UserData;
                var ip = Security.IPAddressHelper.GetClientIPAddress();
                var TOSVersionNumber = Setting.GetSetting("TOSVersionNumber");
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateUserTOSFlag", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserID", userData.UserID);
                        cmd.Parameters.AddWithValue("@AcceptedTOS", 1);
                        cmd.Parameters.AddWithValue("@TOSVersion", TOSVersionNumber);
                        cmd.Parameters.AddWithValue("@IPAddress", ip);

                        try
                        {
                            connection.Open();
                            cmd.ExecuteNonQuery();

                            var userMessage = $"TOS. {Session["UserName"].ToString()} has successfully accepted the TOS. " + Logger.GetStandardErrorMessageEnding();
                            Logger.LogException(null, userMessage, null, 1, 0, 0);

                            userData.AcceptedTOS = true;
                            CompleteLogin(userData);
                        }
                        catch (Exception ex)
                        {
                            var userMessage = $"TOS.An error occurred while accepting the TOS for the user {Session["UserName"].ToString()}. " + Logger.GetStandardErrorMessageEnding();
                            Logger.LogException(ex, userMessage, null, 1, 0, 0);
                            Response.Redirect("~/modules/security/Login.aspx");
                        }
                    }
                }
            }
            else
            {
                var userMessage = $"TOS. {Session["UserName"].ToString()} has successfully accepted the TOS." + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(null, userMessage, null, 1, 0, 0);
                Response.Redirect("~/modules/security/Login.aspx");
            }
        }
    }
}

