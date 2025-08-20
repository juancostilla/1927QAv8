using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using static ems_app.Controllers.User;
using ems_app.Controllers;

namespace ems_app.modules.dashboard
{
    public partial class SuperUser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["VeteranID"] != null)
            {
                string vetId = Request.Cookies["VeteranID"].Value;
                string ActionTaken = Request.Cookies["ActionTaken"].Value;

                Session["VeteranID"] = DecryptDB(vetId);
                Session["ActionTakenCplProcess"] = ActionTaken;
                string url = "";
                string href = "";
                string host = GlobalUtil.GetDatabaseSetting("SiteName");
                //string host = "http://localhost:49573";
                if (ActionTaken.Trim() == "StudentProfile")
                {
                    url = $"{host}/modules/military/Student.aspx";
                }
                else
                {
                    url = $"{host}/modules/military/CPLSummaryReport.aspx";
                }
               
                href = $"{url}";
                Response.Redirect(href);
            
            }

            if (!Page.IsPostBack)
            {
                lblUserName.Text = Session["FirstName"] + " " + Session["LastName"];

                if (Session["UserName"] == null)
                {
                    // Handle null UserName session, redirect to login or show error
                    Response.Redirect("~/Login.aspx");
                    return;
                }
                
                // reset user session variables back to configured college - we use LastOrDefault because on the login screen it loops through all users with the same username so it would always be set to the last record returned.
                UserData userData = Controllers.User.GetUserDataByUserName(Session["UserName"].ToString(), Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                // #1752 - clear sesssion variables when user switches colleges to prevent page-specific settings from carrying over to the new college
                SessionManager.ClearUserSession();
                SessionManager.InitializeUserSession(userData);
                Session["RoleID"] = userData.RoleID;
                Session["CollegeID"] = userData.CollegeID;
                Session["College"] = userData.College;
                Session["CollegeLogo"] = userData.CollegeLogo;
                
                // Fix for missing menu: Initialize role permissions for the new college context
                // This ensures UserRoles session variable and related permissions are properly set
                try
                {
                    ems_app.Common.RoleAccessControl.UpdateSessionRoles();
                    System.Diagnostics.Debug.WriteLine($"SuperUser college switch: Updated session roles for user {userData.UserID} in college {userData.CollegeID}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR updating session roles during college switch: {ex.Message}");
                    // Continue execution - the menu might still work with fallback logic
                }
            }
        }

        private static string DecryptDB(string encText)
        {
            string cipherText = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("Decryt_DB_Email", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("inputText", encText);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    cipherText = (string)reader["Decrypted"];
                }
                finally
                {
                    connection.Close();
                }
            }
            return cipherText;
        }
        protected string FormatContactInfo(object name, object email)
        {
            string nameStr = name as string;
            string emailStr = email as string;

            // both name and email exists
            if (!string.IsNullOrEmpty(nameStr) && !string.IsNullOrEmpty(emailStr))
            {
                return $"{nameStr} | <a href=\"mailto:{emailStr}\">{emailStr}</a>";
            }
            // only name exists
            else if (!string.IsNullOrEmpty(nameStr))
            {
                return nameStr;
            }
            // only email exists
            else if (!string.IsNullOrEmpty(emailStr))
            {
                return $"<a href=\"mailto:{emailStr}\">{emailStr}</a>";
            }
            // name and email does not exist
            else
            {
                return string.Empty;
            }
        }
        protected void lbtnGoToCollege_Click(object sender, EventArgs e)
        {
            var lbtn = sender as LinkButton;
            var item = lbtn.NamingContainer as GridDataItem;
            int tmpRoleID = 0;
            int newCollegeID = (int)item.GetDataKeyValue("CollegeID");

            // CRITICAL FIX: For superusers, we need to find the best available role in the new college
            // instead of just looking for their current role name
            if (Convert.ToBoolean(Session["SuperUser"]) || Convert.ToBoolean(Session["DistrictAdministrator"]))
            {
                tmpRoleID = GetBestSuperUserRoleForCollege(newCollegeID);
                System.Diagnostics.Debug.WriteLine($"SuperUser college switch: Found role ID {tmpRoleID} for college {newCollegeID}");
            }
            else
            {
                // For regular users, use the existing logic
                tmpRoleID = GetRoleByCollege(newCollegeID, (string)Session["RoleName"]);
            }

            if(tmpRoleID > 0)
            {
                // Update all session variables for the new college
                Session["RoleID"] = tmpRoleID;
                Session["rcRoleID"] = tmpRoleID;
                Session["CollegeID"] = newCollegeID;
                Session["rcCollegeID"] = newCollegeID;
                Session["College"] = item.GetDataKeyValue("College").ToString();
                Session["CollegeLogo"] = item.GetDataKeyValue("CollegeLogo").ToString();
                Session["isTestCollege"] = item.GetDataKeyValue("isTestCollege").ToString();
                
                // CRITICAL FIX: Clear and reinitialize user session for the new college
                // This ensures all role-related session data is properly updated
                try
                {
                    // Get the role name for the new role ID
                    string newRoleName = GetRoleNameById(tmpRoleID);
                    Session["RoleName"] = newRoleName;
                    
                    // Update union-of-roles session data for the new college context
                    ems_app.Common.RoleAccessControl.UpdateSessionRoles();
                    
                    // Force update of role permissions for the new college
                    Controllers.RolePermissions.UpdateSessionWithUnionRoles(
                        Convert.ToInt32(Session["UserID"]), 
                        newCollegeID
                    );
                    
                    System.Diagnostics.Debug.WriteLine($"SuperUser college switch via button: Successfully updated all session data for user {Session["UserID"]} in college {newCollegeID} with role {newRoleName} (ID: {tmpRoleID})");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR updating session roles during college switch via button: {ex.Message}");
                    // Continue execution - the menu might still work with fallback logic
                }
                
                Response.Redirect("~/modules/dashboard/Default.aspx", false);
            }
            else
            {
                lblError.Text = "No suitable role found for your access level in the selected college. Unable to switch to college.";
                lblError.Visible = true;
                System.Diagnostics.Debug.WriteLine($"SuperUser college switch FAILED: No role found for college {newCollegeID}");
            }
        }

        /// <summary>
        /// CRITICAL FIX: Gets the best available role for a superuser in the specified college
        /// This addresses the highlighted issue: "If I choose another college as a superuser, the menu is missing"
        /// </summary>
        private int GetBestSuperUserRoleForCollege(int collegeID)
        {
            int retRoleID = 0;
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                // Priority order for superuser roles (highest privilege first)
                string[] preferredRoles = { "Ambassador", "Initiator", "Articulation Officer", "Faculty", "Student Intake Aide" };
                
                foreach (string roleName in preferredRoles)
                {
                    myDataTable.Clear();
                    SqlCommand cmd = new SqlCommand("GetRoleByCollege", conn);
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = collegeID;
                    cmd.Parameters.Add("@RoleName", SqlDbType.VarChar).Value = roleName;
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(myDataTable);
                    
                    if (myDataTable.Rows.Count > 0)
                    {
                        DataRow row = myDataTable.Rows[0];
                        retRoleID = (int)row["RoleID"];
                        System.Diagnostics.Debug.WriteLine($"SuperUser college switch: Using {roleName} role (ID {retRoleID}) for college {collegeID}");
                        break;
                    }
                }
                
                // If no standard roles found, try to find any role for this college
                if (retRoleID == 0)
                {
                    myDataTable.Clear();
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 RoleID, RoleName 
                        FROM ROLES 
                        WHERE CollegeID = @CollegeID 
                        ORDER BY RoleID", conn);
                    cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = collegeID;
                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(myDataTable);
                    
                    if (myDataTable.Rows.Count > 0)
                    {
                        DataRow row = myDataTable.Rows[0];
                        retRoleID = (int)row["RoleID"];
                        string roleName = row["RoleName"].ToString();
                        System.Diagnostics.Debug.WriteLine($"SuperUser college switch: Using fallback role {roleName} (ID {retRoleID}) for college {collegeID}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR getting best SuperUser role for college {collegeID}: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
            return retRoleID;
        }

        /// <summary>
        /// Gets the role name by role ID
        /// </summary>
        private string GetRoleNameById(int roleID)
        {
            string roleName = "Unknown";
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("SELECT RoleName FROM ROLES WHERE RoleID = @RoleID", conn);
                    cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        roleName = result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR getting role name for ID {roleID}: {ex.Message}");
                }
            }
            return roleName;
        }

        protected void rgCollegeList_PreRender(object sender, EventArgs e)
        {
            rgCollegeList.HierarchySettings.ExpandTooltip = "View Contacts";
        }

        public int GetRoleByCollege(int collegeID, string roleName)
        {
            int retRoleID = 0;
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetRoleByCollege", conn);
                cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = collegeID;
                cmd.Parameters.Add("@RoleName", SqlDbType.VarChar).Value = roleName;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
                if(myDataTable.Rows.Count > 0)
                {
                    DataRow row = myDataTable.Rows[0];
                    retRoleID = (int)row["RoleID"];                   
                }  
            }
            finally
            {
                conn.Close();
            }
            return retRoleID;
        }

        protected void rgCollegeList_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == Telerik.Web.UI.RadGrid.ExportToExcelCommandName)
            {
                rgCollegeList.ExportSettings.Excel.Format = Telerik.Web.UI.GridExcelExportFormat.Xlsx;
                rgCollegeList.ExportSettings.FileName = "CollegeDistrictContacts";
                rgCollegeList.ExportSettings.IgnorePaging = true;
                rgCollegeList.ExportSettings.ExportOnlyData = true;
            }
        }

    }
}