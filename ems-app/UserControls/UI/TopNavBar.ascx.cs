﻿﻿﻿﻿﻿using System;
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

        public List<RoleInfo> UserRoles
        {
            get
            {
                // Defensive check for session null or invalid cast
                if (Session["Roles"] != null && Session["Roles"] is List<RoleInfo>)
                {
                    return Session["Roles"] as List<RoleInfo>;
                }
                else
                {
                    // Return empty list if no roles found in session
                    return new List<RoleInfo>();
                }
            }
        }

        protected List<RoleInfo> GetUserRoles()
        {
            return UserRoles;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var roles = Roles;

                if (roles != null && roles.Count > 0)
                {
                    // The role badges are rendered in the ascx markup, so no need to set lblRoles.Text here
                    lblRoles.Text = "";

                    // Bind the Repeater to UserRoles
                    rptUserRoles.DataSource = UserRoles;
                    rptUserRoles.DataBind();

                    // Show help icon for combined permissions explanation
                    helpIcon.Visible = true;

                    // Determine active role based on page context
                    string activeRoleName = DetermineActiveRole(roles);
                    lblActiveRole.Text = "Active Role: " + activeRoleName;
                    lblActiveRole.Visible = true;

                    // Removed manual role switching UI as per union-of-roles model
                    // Hide rcbRoles and lblRoleName
                    lblRoleName.Text = "";
                    lblRoleName.Visible = false;
                    // rcbRoles.Visible = false; // Removed as rcbRoles control is removed from markup and designer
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
                    lblActiveRole.Text = "";
                    lblActiveRole.Visible = false;
                    helpIcon.Visible = false;
                }
            }
        }


        private string DetermineActiveRole(List<dynamic> roles)
        {
            // Get current page path
            string currentPage = HttpContext.Current.Request.Url.AbsolutePath.ToLower();

            // Define pages where Initiator role is most permissive
            string[] initiatorPages = new string[]
            {
                "/modules/military/eligiblecredits.aspx",
                "/modules/military/articulation.aspx",
                "/modules/military/articulationreport.aspx"
                // Add other articulation related pages as needed
            };

            // Define pages where Ambassador role is most permissive
            string[] ambassadorPages = new string[]
            {
                "/modules/ambassador/dashboard.aspx",
                "/modules/ambassador/profile.aspx"
                // Add other ambassador related pages as needed
            };

            // Check if user has Initiator role
            bool hasInitiator = roles.Any(r => r.RoleName.Equals("Initiator", StringComparison.OrdinalIgnoreCase));
            // Check if user has Ambassador role
            bool hasAmbassador = roles.Any(r => r.RoleName.Equals("Ambassador", StringComparison.OrdinalIgnoreCase));

            if (initiatorPages.Contains(currentPage) && hasInitiator)
            {
                return "Initiator";
            }
            else if (ambassadorPages.Contains(currentPage) && hasAmbassador)
            {
                return "Ambassador";
            }
            else if (roles.Count > 0)
            {
                // Default to primary role (lowest stage order)
                return roles[0].RoleName;
            }
            else
            {
                return "No Active Role";
            }
        }

        // Removed manual role switching event handler as per union-of-roles model
        // protected void rcbRoles_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        // {
        //     // No manual role switching allowed
        // }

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

        // Removed server-side HelpIcon_Click event handler to prevent postback and session loss
        // protected void HelpIcon_Click(object sender, EventArgs e)
        // {
        //     // Show a simple alert or modal with explanation of combined permissions
        //     string message = "All permissions from your assigned roles are combined. This means you have access to all features allowed by any of your roles.";
        //     ScriptManager.RegisterStartupScript(this, this.GetType(), "helpMessage", $"alert('{message}');", true);
        // }
    }
}
