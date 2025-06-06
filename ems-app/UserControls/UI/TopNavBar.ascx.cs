﻿using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System.Collections;

namespace ems_app.UserControls.UI
{
    public partial class TopNavBar : System.Web.UI.UserControl
    {
        public string ContextualActiveRole { get; set; }  // Added property to fix error

        public string College
        {
            get { return Session["College"]?.ToString() ?? string.Empty; }
            set { Session["College"] = value; }
        }

        public string RoleName
        {
            get { return Session["RoleName"]?.ToString() ?? string.Empty; }
            set { Session["RoleName"] = value; }
        }

        public int UserID
        {
            get
            {
                int userId = 0;
                int.TryParse(Session["UserID"]?.ToString(), out userId);
                return userId;
            }
            set { Session["UserID"] = value; }
        }

        public string UserName
        {
            get { return Session["UserName"]?.ToString() ?? string.Empty; }
            set { Session["UserName"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Preserve user name display
                hfUsername.Value = Session["FirstName"].ToString() + " " + Session["LastName"].ToString();
                hfApplicationID.Value = GlobalUtil.ReadSetting("AppID").ToString();

                // Display all assigned roles non-intrusively
                var userRoles = Session["UserRoles"] as List<dynamic>;
                string rolesText = "";
                if (userRoles != null && userRoles.Count > 0)
                {
                    rolesText = "You are assigned: " + string.Join(", ", userRoles.Select(r => r.RoleName));
                    // litAssignedRolesList control removed from markup, so no binding here
                    // litAssignedRolesList.Text = string.Join(", ", userRoles.Select(r => r.RoleName));
                }
                else
                {
                    // litAssignedRolesList control removed from markup, so no binding here
                    // litAssignedRolesList.Text = string.Empty;
                }

                // Determine active role based on page context (simplified example)
                string activeRole = Session["RoleName"]?.ToString() ?? "";
                if (userRoles != null && userRoles.Count > 1)
                {
                    string currentUrl = HttpContext.Current.Request.Url.AbsolutePath.ToLower();
                    if (currentUrl.Contains("articulation") && userRoles.Any(r => r.RoleName == "Initiator"))
                    {
                        activeRole = "Initiator";
                    }
                    else if (userRoles.Any(r => r.RoleName == "Ambassador"))
                    {
                        activeRole = "Ambassador";
                    }
                }

                lblUserName.Text = hfUsername.Value;
                lblActiveRole.Text = $"({activeRole})";

                Session["RoleID"] = GetRoleByCollege(Int32.Parse(Session["CollegeID"].ToString()), activeRole);

                // Fix: Ensure Session["CollegeID"] is not null before parsing
                if (Session["CollegeID"] == null)
                {
                    throw new InvalidOperationException("Session[\"CollegeID\"] is null. Cannot determine role.");
                }

                Session["rcRoleID"] = string.IsNullOrEmpty(Session["rcRoleID"]?.ToString()) || Session["rcCollegeID"]?.ToString() != Session["CollegeID"]?.ToString() ? Session["RoleID"]?.ToString() : Session["rcRoleID"]?.ToString();

                Session["rcCollegeID"] = Session["CollegeID"].ToString();

                HtmlGenericControl spanPopup = new HtmlGenericControl("span");
                spanPopup.InnerText = "Logout";

        HtmlGenericControl i = new HtmlGenericControl("i");
        i.Attributes.Add("class", "fa fa-sign-out pull-right");

        linkMenuLogout.Controls.Add(i);
        linkMenuLogout.Controls.Add(spanPopup);

                pnlAvailableRoles.Visible = false;

                if (GlobalUtil.CheckMultipleRoles(Convert.ToInt32(Session["UserID"])) == 1)
                {
                    pnlAvailableRoles.Visible = true;
                }

                if (((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"]) && !HttpContext.Current.Request.Url.AbsoluteUri.Contains("SuperUser.aspx"))
                {
                    litSuperUserMenuItem.Text = "<li><a class=\"dropdown-item\" href=\"../../modules/dashboard/SuperUser.aspx\">Choose Another College</a></li>";
                    litSuperUserMenuItem.Visible = true;
                }
                PotentialBlurb.Visible = false;
                if ((activeRole == "Ambassador" || activeRole == "Initiator") && Convert.ToInt32(GetPotentialUsersCount(Session["CollegeID"].ToString())) > 0)
                {
                    PotentialBlurb.Visible = true;
                    PotentialBlurb.Attributes.Add("title", $"You have {GetPotentialUsersCount(Session["CollegeID"].ToString())} new publicly uploaded students. Click here to view. Please enter student IDs on students that attend your college.");
                    lnkPublicUpload.Text = GetPotentialUsersCount(Session["CollegeID"].ToString());
                }

                if (GlobalUtil.ReadSetting("IsTestEnvironment") == "1")     // QA or SANDBOX
                {
                    litTestEnvironmentDescription.Text = "<B>* " + GlobalUtil.ReadSetting("TestEnvironmentDescription") + " SITE *</B>&nbsp;&nbsp;&nbsp;&nbsp;";
                    hlkTickets.Target = "_blank";
                    hlkTickets.Visible = true;
                }
                else          // PRODUCTION
                {
                    hlkTickets.Target = "_blank";
                }
            }
        }

        protected void linkTopLogout_Click(object sender, EventArgs e)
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

            Response.Redirect(GlobalUtil.ReadSetting("RedirectLoginPage"));
        }

        private string GetPotentialUsersCount(string CollegeID)
        {
            string total = "";
            string queryString = $"select isnull(count(*),0) from veteran where PotentialStudent = 1 and CollegeID = @CollegeID ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                cmd.Parameters.Add(new SqlParameter("@CollegeID", CollegeID));
                var i = cmd.ExecuteScalar();
                if (i != null)
                    total = Convert.ToString(i);
            }

            return total;
        }

        // Removed manual role switch UI handler as per union-of-roles model
        // protected void rcbRoles_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        // {
        //     bool isSuperUser = Session["SuperUser"] != null && (bool)Session["SuperUser"];
        //     bool isDistrictAdmin = Session["DistrictAdministrator"] != null && (bool)Session["DistrictAdministrator"];
        //
        //     if (isSuperUser || isDistrictAdmin)
        //     {
        //         Session["RoleName"] = rcbRoles.SelectedItem.Text;
        //         Session["RoleID"] = rcbRoles.SelectedValue;
        //         Session["rcRoleID"] = rcbRoles.SelectedValue;
        //         Response.Redirect(Request.RawUrl);
        //     }
        //     else
        //     {
        //         // Do nothing for standard users to disable manual switching
        //     }
        // }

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
                if (myDataTable.Rows.Count > 0)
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

        protected void lnkPublicUpload_Click(object sender, EventArgs e)
        {
            // TODO: Add logic to handle the click event for the public upload link
            // For example, redirect to the page showing new publicly uploaded students
            Response.Redirect("~/modules/students/PublicUploads.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
