using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.Security;
using System.Security.Cryptography;
using System.Web.Configuration;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
//using System.Data.Entity;
using System.Data;
using System.Text.RegularExpressions;
using ems_app.Common.infrastructure;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections.Generic;

namespace ems_app.Common.templates
{
    public partial class main : System.Web.UI.MasterPage
    {
        NORCODataContext norco_db = new NORCODataContext();


        public static bool CheckPasswordChanged(int user_id)
        {
            bool exists = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckPasswordChanged] ({user_id});";
                    exists = ((bool)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }
        public static bool IsUserWithEmailSent(int message_id, int user_id, int college_id) 
        {
            bool result = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                 string query_1 = $"select count(*) as totalmessages from [Messages] m inner join TBLUSERS u ON m.ToUserID = u.UserID where m.MessageID = {message_id} and ToUserID = {user_id} AND u.CollegeID = {college_id} and IsSent = 1";
                SqlCommand command = new SqlCommand(query_1, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        if ((int)reader["totalmessages"] > 0)
                        {
                            result = true;
                        }
                    }
                }
                reader.Close();
            }
            return result;
        }

        protected void RadScriptManager1_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
        {
            var userMessage = "An error has occurred. " + Logger.GetStandardErrorMessageEnding().ToString();
            Logger.LogException_Page(e.Exception, "Ajax Timeout", userMessage, Response, 1, 0, Convert.ToInt32(Session["UserID"]), null);
            RadScriptManager1.AsyncPostBackErrorMessage = userMessage;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();


            ViewState.Add("SystemMaintenanceID", new List<int>());																			
            if (!IsPostBack)
            {
                if ((HttpContext.Current.User.Identity.Name != null) && HttpContext.Current.User.Identity.IsAuthenticated)
                {

                    //College Style Sheet
                    //phCollegeStyleSheet.Controls.Add(GlobalUtil.CreateCssLink(Session["StyleSheet"].ToString(), "all"));
                    //App-College Information 
                    pageTitle.InnerHtml = GlobalUtil.ReadSetting("AppName");
                    Session["ResourcePage"] = Request.Url.LocalPath.ToString();

                    CollegeName.InnerText = Session["College"].ToString();

                    TopNavBarMenu.UserName = Session["FirstName"].ToString() + " " + Session["LastName"].ToString();
                    TopNavBarMenu.RoleName = Session["RoleName"].ToString();
                    TopNavBarMenu.College = Session["College"].ToString();
                    TopNavBarMenu.UserID = Convert.ToInt32(Session["UserID"].ToString());
                    

                    //Check if user have acces to resource
                    //var haveAcess = GlobalUtil.HaveAccessUrl(Session["ResourcePage"].ToString(), Convert.ToInt32(Session["RoleID"]));
                    //if (haveAcess == false)
                    //{
                    //    if (!Session["ResourcePage"].ToString().Contains("NoAccess.aspx"))
                    //    {
                    //        Session["RequestesResourcePage"] = Session["ResourcePage"].ToString();
                    //        Response.Redirect("/modules/security/NoAccess.aspx");
                    //    }
                    //}
                    //Set Treeview parameters
                    MAPTreeviewMenu.CollegeID = Convert.ToInt32(Session["CollegeID"]);
                    // For super users, use a special role that shows all menu options
                    if ((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"])
                    {
                        // Use a super user role ID that has access to all menu options
                        // This should be the highest privilege role ID in the system
                        MAPTreeviewMenu.RoleID = GetSuperUserRoleID(Convert.ToInt32(Session["CollegeID"]));
                    }
                    else
                    {
                        MAPTreeviewMenu.RoleID = Convert.ToInt32(Session["RoleID"]);
                    }
                    MAPTreeviewMenu.ApplicationID = Convert.ToInt32(GlobalUtil.ReadSetting("AppID"));
                    MAPTreeviewMenu.UserID = Convert.ToInt32(Session["UserID"]);

                    //Get and display notifications
                    if (rgSystemAlerts.Items.Count > 0)
                    {
                        pnlRgAlerts.Visible = true;
                    }
                    ShowNotifications(Convert.ToInt32(Session["UserID"]));
                    //hfUserStageOrder.Value = Session["UserStageOrder"].ToString();
                    hfUserStageOrder.Value = norco_db.GetStageOrderByRoleId(Convert.ToInt32(Session["CollegeID"]), Convert.ToInt32(Session["RoleID"])).ToString();

                    if (Convert.ToBoolean(Session["ChangedPassword"]) == false)
                    {
                        if (!IsUserWithEmailSent(Convert.ToInt32(Session["MessageID"]), Convert.ToInt32(Session["UserID"]), Convert.ToInt32(Session["CollegeID"]))) 
                        {
                            Response.Redirect("~/modules/security/ChangePassword.aspx");
                        }
                    }
                }
                else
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
            else
            {
                // get and display notifications on postback
                ShowNotifications(Convert.ToInt32(Session["UserID"]));
            }
        }
        private void DisplayUpdates(DataTable updates)
        {
            if (updates.Rows.Count == 0)
            {
                return;
            }

            pnlUpdates.Visible = true;
        }

        private DataTable GetNotificationsPast(int userID)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@UserID", userID)
            };

            var dt = Database.ExecuteStoredProcedure("spSystemMaintenance_ListPastForUser", parameters);

            return dt;
        }


        private void InsertUserDismiss(int userID, int sysMaintenanceID, int noticeType)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@UserID", userID),
                new SqlParameter("@SystemMaintenanceID", sysMaintenanceID),
                new SqlParameter("@NoticeType", noticeType)
            };

            Database.ExecuteStoredProcedure("spSystemMaintenance_InsertUserDismiss", parameters);
        }

        /// <summary>
        /// Safely gets a session value as boolean with null checking
        /// </summary>
        /// <param name="sessionKey">The session key to retrieve</param>
        /// <param name="defaultValue">Default value if session is null</param>
        /// <returns>Session value as boolean or default value</returns>
        private bool GetSessionValueAsBool(string sessionKey, bool defaultValue = false)
        {
            var sessionValue = Session[sessionKey]?.ToString();
            if (string.IsNullOrEmpty(sessionValue))
                return defaultValue;
            
            if (bool.TryParse(sessionValue, out bool result))
                return result;
            
            return defaultValue;
        }

        private void ShowNotifications(int userID)
        {
            // Safely check SystemNotificationUpdate session variable
            if (GetSessionValueAsBool("SystemNotificationUpdate"))
            {
                var sysMaintenancePrior = GetNotificationsPast(userID);
                DisplayUpdates(sysMaintenancePrior);
            }
        }


        protected void lbDismissAlert_Click(object sender, EventArgs e)
        {
            Session["SystemNotificationAlert"] = false;
            pnlRgAlerts.Visible = false;
        }


        protected void lbDismissUpdate_Click(object sender, EventArgs e)
        {
            Session["SystemNotificationUpdate"] = false;
            pnlUpdates.Visible = false;
        }

        protected void rgSystemAlerts_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                switch (e.CommandName)
                {
                    case "DismissAlert":
                        GridDataItem item = (GridDataItem)e.Item;
                        int systemMaintenanceID = (Int32)item.GetDataKeyValue("NotificationID");
                        var userIDResult = Int32.TryParse(Session["UserID"].ToString(), out int userID);
                        InsertUserDismiss(userID, systemMaintenanceID, 2);

                        rgSystemAlerts.DataBind();

                        break;
                }
            }
        }

        protected void rgSystemAlerts_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem gridItem = e.Item as GridDataItem;
                foreach (GridColumn column in rgSystemAlerts.MasterTableView.RenderColumns)
                {
                    if (column.UniqueName == "InfoIcon")
                    {
                        var changeDetail = gridItem.GetDataKeyValue("ChangeDetails");
                        gridItem[column.UniqueName].ToolTip = changeDetail.ToString();
                    }
                }
            }
        }

        protected void rgSystemAlerts_PreRender(object sender, EventArgs e)
        {
            // Safely check SystemNotificationAlert session variable
            if (rgSystemAlerts.Items.Count > 0 && GetSessionValueAsBool("SystemNotificationAlert"))
            {
                pnlRgAlerts.Visible = true;
            }
            else
            {
                pnlRgAlerts.Visible = false;
            }
        }

        /// <summary>
        /// Gets the super user role ID that has access to all menu options
        /// For super users, we want to use the Ambassador role which typically has the highest privileges
        /// </summary>
        /// <param name="collegeID">The college ID</param>
        /// <returns>Role ID for super user access</returns>
        private int GetSuperUserRoleID(int collegeID)
        {
            int retRoleID = 0;
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                // Try to get Ambassador role first as it typically has the most privileges
                SqlCommand cmd = new SqlCommand("GetRoleByCollege", conn);
                cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = collegeID;
                cmd.Parameters.Add("@RoleName", SqlDbType.VarChar).Value = "Ambassador";
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
                if (myDataTable.Rows.Count > 0)
                {
                    DataRow row = myDataTable.Rows[0];
                    retRoleID = (int)row["RoleID"];
                    System.Diagnostics.Debug.WriteLine($"SuperUser menu: Using Ambassador role ID {retRoleID} for college {collegeID}");
                }
                else
                {
                    // If Ambassador role doesn't exist, try other high-privilege roles in order
                    string[] fallbackRoles = { "Initiator", "Articulation Officer", "Faculty" };
                    
                    foreach (string roleName in fallbackRoles)
                    {
                        myDataTable.Clear();
                        cmd.Parameters["@RoleName"].Value = roleName;
                        adp.Fill(myDataTable);
                        if (myDataTable.Rows.Count > 0)
                        {
                            DataRow row = myDataTable.Rows[0];
                            retRoleID = (int)row["RoleID"];
                            System.Diagnostics.Debug.WriteLine($"SuperUser menu: Using fallback role {roleName} (ID {retRoleID}) for college {collegeID}");
                            break;
                        }
                    }
                    
                    // Final fallback to user's current role if no standard roles exist
                    if (retRoleID == 0 && Session["RoleID"] != null)
                    {
                        retRoleID = Convert.ToInt32(Session["RoleID"]);
                        System.Diagnostics.Debug.WriteLine($"SuperUser menu: Using user's current role ID {retRoleID} as final fallback for college {collegeID}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR getting SuperUser role ID for college {collegeID}: {ex.Message}");
                // Final fallback to user's current role
                if (Session["RoleID"] != null)
                {
                    retRoleID = Convert.ToInt32(Session["RoleID"]);
                }
            }
            finally
            {
                conn.Close();
            }
            return retRoleID;
        }
    }
}
