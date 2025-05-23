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

namespace ems_app.UserControls.UI
{
    public partial class TopNavBar : System.Web.UI.UserControl
    {
        private string user_name = "";
        private string role_name = "";
        private string college = "";
        private int user_id;

        public string UserName
        {
            get { return user_name; }
            set { user_name = value; }
        }
        public string RoleName
        {
            get { return role_name; }
            set { role_name = value; }
        }
        public string College
        {
            get { return college; }
            set { college = value; }
        }
        public int UserID { get { return user_id; } set { user_id = value; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                hfUsername.Value = Session["FirstName"].ToString() + " " + Session["LastName"].ToString();
                hfApplicationID.Value = GlobalUtil.ReadSetting("AppID").ToString();

                var roles = Session["Roles"] as List<dynamic>;
                if (roles != null && roles.Count > 0)
                {
                    // Display all assigned roles in a non-intrusive way (profile menu)
                    string allRoles = string.Join(", ", roles.Select(r => r.RoleName));
                    lblRoles.Text = "You are assigned: " + allRoles;

                    // Determine active role based on current page context
                    string currentPage = HttpContext.Current.Request.Url.AbsolutePath.ToLower();

                    // Define pages where Initiator is most permissive
                    var initiatorPages = new List<string>
                    {
                        "/modules/cpl/eligiblecredits.aspx",
                        "/modules/cpl/articulationrelatedpage.aspx"
                        // Add other pages as needed
                    };

                    // Define pages where Ambassador is most permissive
                    var ambassadorPages = new List<string>
                    {
                        "/modules/ambassador/somepage.aspx"
                        // Add other pages as needed
                    };

                    // Default active role is first role
                    dynamic activeRole = roles[0];

                    // Check if user has both Initiator and Ambassador roles
                    bool hasInitiator = roles.Any(r => r.RoleName.ToLower() == "initiator");
                    bool hasAmbassador = roles.Any(r => r.RoleName.ToLower() == "ambassador");

                    if (hasInitiator && hasAmbassador)
                    {
                        if (initiatorPages.Contains(currentPage))
                        {
                            activeRole = roles.First(r => r.RoleName.ToLower() == "initiator");
                        }
                        else if (ambassadorPages.Contains(currentPage))
                        {
                            activeRole = roles.First(r => r.RoleName.ToLower() == "ambassador");
                        }
                    }

                    // Set active role in session and display in header
                    Session["ActiveRoleID"] = activeRole.RoleID;
                    Session["ActiveRoleName"] = activeRole.RoleName;
                    lblRoleName.Text = "Active Role: " + activeRole.RoleName;
                    lblRoleName.Visible = true;

                    // Set primary role ID for backward compatibility
                    Session["RoleID"] = activeRole.RoleID;
                    Session["RoleName"] = activeRole.RoleName;
                }
                else
                {
                    Session["RoleID"] = 0;
                    Session["RoleName"] = "";
                    Session["ActiveRoleID"] = 0;
                    Session["ActiveRoleName"] = "";
                    lblRoles.Text = "";
                    lblRoleName.Text = "";
                    lblRoleName.Visible = false;
                }
            }
        }

        protected void rcbRoles_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            // Disable manual switching of roles under normal usage as per spec
            // So this event handler will be left empty or can be removed if no longer needed
        }

        protected void lnkPublicUpload_Click(object sender, EventArgs e)
        {
            Session["PotentialStudent"] = 1;
            Response.Redirect("/modules/military/StudentList.aspx");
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

        protected Label lblRoles;
        // Removed duplicate declaration of rcbRoles to fix CS0102 error
        // protected Telerik.Web.UI.RadComboBox rcbRoles;
    }
}
