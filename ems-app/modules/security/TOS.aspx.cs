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
            if (!IsPostBack)
            {
                var TOSVersionNumber = ConfigurationManager.AppSettings["TOSVersionNumber"];

                if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + TOSVersionNumber + ".pdf"))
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
                                    File.WriteAllBytes(AppDomain.CurrentDomain.BaseDirectory + TOSVersionNumber + ".pdf", filedata);
                                }
                                reader.Close();
                            }
                        }
                    }
                }

                RadPdfViewer1.PdfjsProcessingSettings.File = @"../../" + TOSVersionNumber + ".pdf";
            }
        }

        private void CompleteLogin(UserData userData)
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

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["TempUserData"] != null)
                {
                    var userData = Session["TempUserData"] as UserData;
                    // sql stuff to change the value of the user
                    CompleteLogin(userData);
                }
            }
            catch (Exception ex)
            {
                var userMessage = $"TOS.An error occurred while accepting the TOS for the user {Session["UserName"].ToString()}. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, null, 1, 0, 0);
            }
        }
    }
}

